using Microsoft.AspNetCore.Mvc;
using PROG2231.Web.Controllers.api;
using PROG2231.Web.Data;
using PROG2231.Web.Models;
using Xunit;

namespace PROG2231.Tests;

public class PostsApiControllerTests
{
    private static Post CreateSamplePost(string title = "Sample Post", int categoryId = 1)
    {
        return new Post
        {
            Title = title,
            Excerpt = "Sample excerpt",
            Content = "Sample post content body.",
            Author = "Test Author",
            CategoryId = categoryId
        };
    }

    [Fact]
    public async Task GetPosts_ReturnsAllPostsOrderedByCreatedAtDescending()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        context.Categories.Add(new Category { Id = 1, Name = "General", Description = "Default category" });
        Post older = CreateSamplePost("Older Post");
        older.CreatedAt = DateTime.UtcNow.AddHours(-2);

        Post newer = CreateSamplePost("Newer Post");
        newer.CreatedAt = DateTime.UtcNow;

        context.Posts.AddRange(older, newer);
        await context.SaveChangesAsync();

        PostsApiController controller = new PostsApiController(context);
        ActionResult<IEnumerable<Post>> result = await controller.GetPosts();

        List<Post> posts = Assert.IsAssignableFrom<IEnumerable<Post>>(result.Value).ToList();
        Assert.Equal(2, posts.Count);
        Assert.Equal("Newer Post", posts[0].Title);
        Assert.Equal("Older Post", posts[1].Title);
    }

    [Fact]
    public async Task GetPost_ExistingId_ReturnsPost()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        context.Categories.Add(new Category { Id = 1, Name = "General", Description = "Default category" });

        Post post = CreateSamplePost("Single Post");
        context.Posts.Add(post);
        await context.SaveChangesAsync();

        PostsApiController controller = new PostsApiController(context);
        ActionResult<Post> result = await controller.GetPost(post.Id);

        Post? returned = result.Value;
        Assert.NotNull(returned);
        Assert.Equal(post.Id, returned.Id);
        Assert.Equal("Single Post", returned.Title);
    }

    [Fact]
    public async Task GetPost_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        PostsApiController controller = new PostsApiController(context);

        ActionResult<Post> result = await controller.GetPost(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostPost_ValidPost_CreatesAndReturnsCreatedAtAction()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        PostsApiController controller = new PostsApiController(context);
        Post newPost = CreateSamplePost("Created Post");

        ActionResult<Post> result = await controller.PostPost(newPost);

        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Post createdPost = Assert.IsType<Post>(createdResult.Value);
        Assert.Equal("Created Post", createdPost.Title);
        Assert.True(createdPost.Id > 0);
        Assert.Equal(1, context.Posts.Count());
    }

    [Fact]
    public async Task PutPost_MismatchedId_ReturnsBadRequest()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Post post = CreateSamplePost("Original");
        context.Posts.Add(post);
        await context.SaveChangesAsync();

        PostsApiController controller = new PostsApiController(context);
        post.Title = "Updated";

        IActionResult result = await controller.PutPost(post.Id + 1, post);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutPost_ExistingId_UpdatesPostAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Post post = CreateSamplePost("Original Title");
        context.Posts.Add(post);
        await context.SaveChangesAsync();

        PostsApiController controller = new PostsApiController(context);
        Post updatedPayload = new Post
        {
            Id = post.Id,
            Title = "Updated Title",
            Excerpt = "Updated excerpt",
            Content = "Updated content",
            Author = "Updated Author",
            PostImage = "https://example.com/new.jpg",
            CategoryId = post.CategoryId
        };

        IActionResult result = await controller.PutPost(post.Id, updatedPayload);

        Assert.IsType<NoContentResult>(result);
        Post? saved = await context.Posts.FindAsync(post.Id);
        Assert.NotNull(saved);
        Assert.Equal("Updated Title", saved.Title);
        Assert.Equal("Updated Author", saved.Author);
    }

    [Fact]
    public async Task DeletePost_ExistingId_RemovesPostAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Post post = CreateSamplePost("To Delete");
        context.Posts.Add(post);
        await context.SaveChangesAsync();

        PostsApiController controller = new PostsApiController(context);
        IActionResult result = await controller.DeletePost(post.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.Posts);
    }

    [Fact]
    public async Task DeletePost_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        PostsApiController controller = new PostsApiController(context);

        IActionResult result = await controller.DeletePost(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
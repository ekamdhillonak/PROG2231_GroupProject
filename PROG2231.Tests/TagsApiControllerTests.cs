using Microsoft.AspNetCore.Mvc;
using PROG2231.Web.Controllers.api;
using PROG2231.Web.Data;
using PROG2231.Web.Models;
using Xunit;

namespace PROG2231.Tests;

public class TagsApiControllerTests
{
    [Fact]
    public async Task GetTags_ReturnsTagsOrderedByName()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        context.Tags.AddRange(
            new Tag { Name = "EntityFramework" },
            new Tag { Name = "AspNetCore" }
        );
        await context.SaveChangesAsync();

        TagsApiController controller = new TagsApiController(context);
        ActionResult<IEnumerable<Tag>> result = await controller.GetTags();

        List<Tag> tags = Assert.IsAssignableFrom<IEnumerable<Tag>>(result.Value).ToList();
        Assert.Equal(2, tags.Count);
        Assert.Equal("AspNetCore", tags[0].Name);
        Assert.Equal("EntityFramework", tags[1].Name);
    }

    [Fact]
    public async Task GetTag_ExistingId_ReturnsTag()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Tag tag = new Tag { Name = "CSharp" };
        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        TagsApiController controller = new TagsApiController(context);
        ActionResult<Tag> result = await controller.GetTag(tag.Id);

        Tag? returned = result.Value;
        Assert.NotNull(returned);
        Assert.Equal(tag.Id, returned.Id);
        Assert.Equal("CSharp", returned.Name);
    }

    [Fact]
    public async Task GetTag_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        TagsApiController controller = new TagsApiController(context);

        ActionResult<Tag> result = await controller.GetTag(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostTag_ValidTag_CreatesAndReturnsCreatedAtAction()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        TagsApiController controller = new TagsApiController(context);
        Tag newTag = new Tag { Name = "SQLite" };

        ActionResult<Tag> result = await controller.PostTag(newTag);

        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Tag createdTag = Assert.IsType<Tag>(createdResult.Value);
        Assert.Equal("SQLite", createdTag.Name);
        Assert.True(createdTag.Id > 0);
        Assert.Equal(1, context.Tags.Count());
    }

    [Fact]
    public async Task PutTag_MismatchedId_ReturnsBadRequest()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Tag tag = new Tag { Name = "Original" };
        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        TagsApiController controller = new TagsApiController(context);
        tag.Name = "Updated";

        IActionResult result = await controller.PutTag(tag.Id + 1, tag);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutTag_ExistingId_UpdatesTagAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Tag tag = new Tag { Name = "Old Tag" };
        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        TagsApiController controller = new TagsApiController(context);
        Tag updatedPayload = new Tag
        {
            Id = tag.Id,
            Name = "New Tag"
        };

        IActionResult result = await controller.PutTag(tag.Id, updatedPayload);

        Assert.IsType<NoContentResult>(result);
        Tag? saved = await context.Tags.FindAsync(tag.Id);
        Assert.NotNull(saved);
        Assert.Equal("New Tag", saved.Name);
    }

    [Fact]
    public async Task DeleteTag_ExistingId_RemovesTagAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Tag tag = new Tag { Name = "Temporary" };
        context.Tags.Add(tag);
        await context.SaveChangesAsync();

        TagsApiController controller = new TagsApiController(context);
        IActionResult result = await controller.DeleteTag(tag.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.Tags);
    }

    [Fact]
    public async Task DeleteTag_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        TagsApiController controller = new TagsApiController(context);

        IActionResult result = await controller.DeleteTag(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
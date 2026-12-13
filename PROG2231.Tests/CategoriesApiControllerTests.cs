using Microsoft.AspNetCore.Mvc;
using PROG2231.Web.Controllers.api;
using PROG2231.Web.Data;
using PROG2231.Web.Models;
using Xunit;

namespace PROG2231.Tests;

public class CategoriesApiControllerTests
{
    [Fact]
    public async Task GetCategories_ReturnCategoriesOrderedByName()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        context.Categories.AddRange(
            new Category { Name = "Tech", Description = "Technology articles" },
            new Category { Name = "Announcements", Description = "Site updates" }
        );
        await context.SaveChangesAsync();

        CategoriesApiController controller = new CategoriesApiController(context);
        ActionResult<IEnumerable<Category>> result = await controller.GetCategories();

        List<Category> categories = Assert.IsAssignableFrom<IEnumerable<Category>>(result.Value).ToList();
        Assert.Equal(2, categories.Count);
        Assert.Equal("Announcements", categories[0].Name);
        Assert.Equal("Tech", categories[1].Name);
    }

    [Fact]
    public async Task GetCategory_ExistingId_ReturnsCategory()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Category category = new Category { Name = "Tutorials", Description = "Step-by-step guides" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        CategoriesApiController controller = new CategoriesApiController(context);
        ActionResult<Category> result = await controller.GetCategory(category.Id);

        Category? returned = result.Value;
        Assert.NotNull(returned);
        Assert.Equal(category.Id, returned.Id);
        Assert.Equal("Tutorials", returned.Name);
    }

    [Fact]
    public async Task GetCategory_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        CategoriesApiController controller = new CategoriesApiController(context);

        ActionResult<Category> result = await controller.GetCategory(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostCategory_ValidCategory_CreatesAndReturnsCreatedAtAction()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        CategoriesApiController controller = new CategoriesApiController(context);
        Category newCategory = new Category { Name = "News", Description = "Latest news" };

        ActionResult<Category> result = await controller.PostCategory(newCategory);

        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Category createdCategory = Assert.IsType<Category>(createdResult.Value);
        Assert.Equal("News", createdCategory.Name);
        Assert.True(createdCategory.Id > 0);
        Assert.Equal(1, context.Categories.Count());
    }

    [Fact]
    public async Task PutCategory_MismatchedId_ReturnsBadRequest()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Category category = new Category { Name = "Original", Description = "Desc" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        CategoriesApiController controller = new CategoriesApiController(context);
        category.Name = "Updated";

        IActionResult result = await controller.PutCategory(category.Id + 1, category);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutCategory_ExistingId_UpdatesCategoryAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Category category = new Category { Name = "Old Name", Description = "Old Desc" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        CategoriesApiController controller = new CategoriesApiController(context);
        Category updatedPayload = new Category
        {
            Id = category.Id,
            Name = "New Name",
            Description = "New Desc"
        };

        IActionResult result = await controller.PutCategory(category.Id, updatedPayload);

        Assert.IsType<NoContentResult>(result);
        Category? saved = await context.Categories.FindAsync(category.Id);
        Assert.NotNull(saved);
        Assert.Equal("New Name", saved.Name);
        Assert.Equal("New Desc", saved.Description);
    }

    [Fact]
    public async Task DeleteCategory_ExistingId_RemovesCategoryAndReturnsNoContent()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        Category category = new Category { Name = "Remove Me", Description = "Temp" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        CategoriesApiController controller = new CategoriesApiController(context);
        IActionResult result = await controller.DeleteCategory(category.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(context.Categories);
    }

    [Fact]
    public async Task DeleteCategory_NonExistentId_ReturnsNotFound()
    {
        await using ApplicationDbContext context = DbContextFactory.CreateInMemoryContext();
        CategoriesApiController controller = new CategoriesApiController(context);

        IActionResult result = await controller.DeleteCategory(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
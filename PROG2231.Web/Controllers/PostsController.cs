using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Data;
using PROG2231.Web.Models;

namespace PROG2231.Web.Controllers;

// Handles public post reading and authenticated CRUD operations for blog posts.
public class PostsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PostsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Public post details page including category and tags.
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Post? post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return View(post);

    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await PopulateFormDropdownsAsync();
        return View(new Post());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Post post, int[] selectedTagIds)
    {
        if (ModelState.IsValid)
        {
            post.CreatedAt = DateTime.UtcNow;
            foreach (int tagId in selectedTagIds.Distinct())
            {
                post.PostTags.Add(new PostTag { TagId = tagId });
            }

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        await PopulateFormDropdownsAsync(post.CategoryId, selectedTagIds);
        return View(post);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Post? post = await _context.Posts
            .Include(p => p.PostTags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        int[] selectedTagIds = post.PostTags.Select(pt => pt.TagId).ToArray();
        await PopulateFormDropdownsAsync(post.CategoryId, selectedTagIds);
        return View(post);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Post post, int[] selectedTagIds)
    {
        if (id != post.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            Post? existingPost = await _context.Posts
                .Include(p => p.PostTags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingPost == null)
            {
                return NotFound();
            }

            existingPost.Title = post.Title;
            existingPost.Excerpt = post.Excerpt;
            existingPost.Content = post.Content;
            existingPost.Author = post.Author;
            existingPost.PostImage = post.PostImage;
            existingPost.CategoryId = post.CategoryId;

            existingPost.PostTags.Clear();
            foreach (int tagId in selectedTagIds.Distinct())
            {
                existingPost.PostTags.Add(new PostTag { PostId = existingPost.Id, TagId = tagId });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = existingPost.Id });
        }

        await PopulateFormDropdownsAsync(post.CategoryId, selectedTagIds);
        return View(post);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Post? post = await _context.Posts
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        Post? post = await _context.Posts
            .Include(p => p.PostTags)
            .FirstOrDefaultAsync(p=> p.Id == id);
        
        if (post != null)
        {
            _context.PostTags.RemoveRange(post.PostTags);
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", "Dashboard");
    
    }

    // Loads categories and tags for Create and Edit forms.
    private async Task PopulateFormDropdownsAsync(int? selectedCategoryId = null, int[]? selectedTagIds = null)
    {
        List<Category> categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();
        
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        ViewBag.Tags = await _context.Tags
            .OrderBy(t => t.Name)
            .ToListAsync();
        ViewBag.SelectedTagIds = selectedTagIds ?? Array.Empty<int>();
    }
}
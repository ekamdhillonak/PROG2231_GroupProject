using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Data;
using PROG2231.Web.Models;

namespace PROG2231.Web.Controllers.api;

[Route("api/[controller]")]
[ApiController]
public class PostsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PostsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/PostsApi
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
    {
        return await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    // GET: api/PostsApi/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Post>> GetPost(int id)
    {
        Post? post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return post;
    }

    // POST: api/PostsApi
    [HttpPost]
    public async Task<ActionResult<Post>> PostPost(Post post)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        post.CreatedAt = DateTime.UtcNow;
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
    }

    // PUT: api/PostsApi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPost(int id, Post post)
    {
        if (id != post.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Post? existing = await _context.Posts.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Title = post.Title;
        existing.Excerpt = post.Excerpt;
        existing.Content = post.Content;
        existing.Author = post.Author;
        existing.PostImage = post.PostImage;
        existing.CategoryId = post.CategoryId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/PostsApi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        Post? post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            return NotFound();
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
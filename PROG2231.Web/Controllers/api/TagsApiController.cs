using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Data;
using PROG2231.Web.Models;

namespace PROG2231.Web.Controllers.api;

[Route("api/[controller]")]
[ApiController]
public class TagsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TagsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/TagsApi
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tag>>> GetTags()
    {
        return await _context.Tags
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    // GET: api/TagsApi/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Tag>> GetTag(int id)
    {
        Tag? tag = await _context.Tags.FindAsync(id);
        if (tag == null)
        {
            return NotFound();
        }

        return tag;
    }

    // POST: api/TagsApi
    [HttpPost]
    public async Task<ActionResult<Tag>> PostTag(Tag tag)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, tag);
    }

    // PUT: api/TagsApi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTag(int id, Tag tag)
    {
        if (id != tag.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Tag? existing = await _context.Tags.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = tag.Name;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/TagsApi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        Tag? tag = await _context.Tags.FindAsync(id);
        if (tag == null)
        {
            return NotFound();
        }

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
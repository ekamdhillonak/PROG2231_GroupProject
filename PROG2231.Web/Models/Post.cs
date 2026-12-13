using System.ComponentModel.DataAnnotations;

namespace PROG2231.Web.Models;

// Represents a blog or news post with URL-based PostImage, Category, and Tags.
public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Excerpt is required.")]
    [StringLength(300, ErrorMessage = "Excerpt cannot exceed 300 characters.")]
    [Display(Name = "Short Excerpt")]
    public string Excerpt { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required.")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
    public string Author { get; set; } = string.Empty;

    // URL-based image link for the post.
    [Url(ErrorMessage = "Please enter a valid image URL.")]
    [Display(Name = "Post Image URL")]
    public string? PostImage { get; set; }

    [Display(Name = "Published Date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<PostTag> PostTags { get; set; } = new();
}

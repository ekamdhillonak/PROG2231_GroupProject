using System.ComponentModel.DataAnnotations;

namespace PROG2231.Web.Models;

// Represents a blog category with a one-to-many relationship to Post.
public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(60, ErrorMessage = "Category name cannot exceed 60 characters.")]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
    public string? Description { get; set; }

    // Posts assigned to this category.
    public List<Post> Posts { get; set; } = new();
}
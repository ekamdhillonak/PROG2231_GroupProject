using System.ComponentModel.DataAnnotations;

namespace PROG2231.Web.Models;

// Represents a keyword tag linked to posts through the PostTag join table.
public class Tag
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tag name is required")]
    [StringLength(40, ErrorMessage = "Tag name cannot exceed 40 characters.")]
    [Display(Name = "Tag Name")]
    public string Name { get; set; } = string.Empty;

    // Join records connecting this tag to posts.
    public List<PostTag> PostTags { get; set; } = new();
}
namespace PROG2231.Web.Models;

// Join entity linking Post and Tag in a many-to-many relationship.
public class PostTag
{
    public int PostId { get; set; }
    public Post? Post { get; set; }

    public int TagId { get; set; }
    public Tag? Tag { get; set; }


}
namespace BlogApp.Models
{
  public class CommentViewModel
  {
    public int PostId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public IFormFile? ImageFile { get; set; }
  }
}
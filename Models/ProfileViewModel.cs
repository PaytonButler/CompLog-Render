namespace BlogApp.Models
{
  public class ProfileViewModel
  {
    public AppUser User { get; set; } = null!;
    public List<Post> Posts { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
    public bool IsOwnProfile { get; set; }
  }
}
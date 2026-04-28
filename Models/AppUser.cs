using Microsoft.AspNetCore.Identity;

namespace BlogApp.Models
{
  public class AppUser : IdentityUser
  {
    public string DisplayName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
  }
}
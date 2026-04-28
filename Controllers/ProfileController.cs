using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
  public class ProfileController : Controller
  {
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public ProfileController(AppDbContext context, UserManager<AppUser> userManager)
    {
      _context = context;
      _userManager = userManager;
    }

    public async Task<IActionResult> Index(string username)
    {
      var user = await _userManager.Users
          .FirstOrDefaultAsync(u => u.DisplayName == username);

      if (user == null) return NotFound();

      var posts = await _context.Posts
          .Include(p => p.Images)
          .Where(p => p.UserId == user.Id)
          .OrderByDescending(p => p.CreatedAt)
          .ToListAsync();

      var comments = await _context.Comments
          .Where(c => c.UserId == user.Id && c.ParentCommentId == null)
          .OrderByDescending(c => c.CreatedAt)
          .Take(10)
          .ToListAsync();

      var currentUser = await _userManager.GetUserAsync(User);

      var model = new ProfileViewModel
      {
        User = user,
        Posts = posts,
        Comments = comments,
        IsOwnProfile = currentUser?.Id == user.Id
      };

      return View(model);
    }

    [Authorize]
    public async Task<IActionResult> Edit()
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null) return Unauthorized();
      return View(user);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string bio)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null) return Unauthorized();

      user.Bio = bio;
      await _userManager.UpdateAsync(user);

      return RedirectToAction(nameof(Index), new { username = user.DisplayName });
    }
  }
}
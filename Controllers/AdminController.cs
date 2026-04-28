using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
  [Authorize(Roles = "Admin")]
  public class AdminController : Controller
  {
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public AdminController(AppDbContext context, UserManager<AppUser> userManager)
    {
      _context = context;
      _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
      var totalPosts = await _context.Posts.CountAsync();
      var totalComments = await _context.Comments.CountAsync();
      var totalUsers = await _context.Users.CountAsync();
      var totalLikes = await _context.PostLikes.CountAsync();

      var recentPosts = await _context.Posts
          .OrderByDescending(p => p.CreatedAt)
          .Take(5)
          .ToListAsync();

      var recentComments = await _context.Comments
          .OrderByDescending(c => c.CreatedAt)
          .Take(5)
          .ToListAsync();

      var allUsers = await _userManager.Users.ToListAsync();

      ViewBag.TotalPosts = totalPosts;
      ViewBag.TotalComments = totalComments;
      ViewBag.TotalUsers = totalUsers;
      ViewBag.TotalLikes = totalLikes;
      ViewBag.RecentPosts = recentPosts;
      ViewBag.RecentComments = recentComments;
      ViewBag.AllUsers = allUsers;

      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string userId)
    {
      var user = await _userManager.FindByIdAsync(userId);
      if (user != null)
        await _userManager.DeleteAsync(user);
      return RedirectToAction(nameof(Index));
    }
  }
}
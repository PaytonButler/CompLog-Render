using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using BlogApp.Services;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Controllers
{
  public class CommentsController : Controller
  {
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly CloudinaryService _cloudinaryService;

    public CommentsController(AppDbContext context, UserManager<AppUser> userManager, CloudinaryService CloudinaryService)
    {
      _context = context;
      _userManager = userManager;
      _cloudinaryService = CloudinaryService;
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommentViewModel model)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null) return Unauthorized();

      if (string.IsNullOrWhiteSpace(model.Content))
        return RedirectToAction("Details", "Posts", new { id = model.PostId });

      var comment = new Comment
      {
        Content = model.Content,
        Author = user.DisplayName,
        UserId = user.Id,
        PostId = model.PostId,
        ParentCommentId = model.ParentCommentId,
        CreatedAt = DateTime.UtcNow
      };

      if (model.ImageFile != null && model.ImageFile.Length > 0)
        comment.ImageUrl = await _cloudinaryService.UploadAsync(model.ImageFile);

      ModelState.Remove("Author");
      ModelState.Remove("UserId");
      ModelState.Remove("Post");

      _context.Comments.Add(comment);
      await _context.SaveChangesAsync();

      return RedirectToAction("Details", "Posts", new { id = model.PostId });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
      var comment = await _context.Comments
          .Include(c => c.Replies)
          .FirstOrDefaultAsync(c => c.Id == id);

      if (comment == null) return NotFound();

      var user = await _userManager.GetUserAsync(User);
      var isAdmin = User.IsInRole("Admin");

      if (user == null || (comment.UserId != user.Id && !isAdmin))
        return Forbid();

      if (!string.IsNullOrEmpty(comment.ImageUrl))
        await _cloudinaryService.DeleteAsync(comment.ImageUrl);

      foreach (var reply in comment.Replies)
      {
        if (!string.IsNullOrEmpty(reply.ImageUrl))
          await _cloudinaryService.DeleteAsync(reply.ImageUrl);
      }

      _context.Comments.Remove(comment);
      await _context.SaveChangesAsync();

      return RedirectToAction("Details", "Posts", new { id = comment.PostId });
    }
  }
}
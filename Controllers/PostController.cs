using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using BlogApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BlogApp.Controllers
{
  public class PostsController : Controller
  {
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly CloudinaryService _CloudinaryService;

    public PostsController(AppDbContext context, UserManager<AppUser> userManager, CloudinaryService CloudinaryService)
    {
      _context = context;
      _userManager = userManager;
      _CloudinaryService = CloudinaryService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
      int pageSize = 6;

      var query = _context.Posts
          .Include(p => p.Images)
          .OrderByDescending(p => p.CreatedAt)
          .AsQueryable();

      if (!string.IsNullOrWhiteSpace(search))
        query = query.Where(p => p.Title.Contains(search) || p.Content.Contains(search) || p.Author.Contains(search));

      var allPosts = await query.ToListAsync();

      var featured = string.IsNullOrWhiteSpace(search) ? allPosts.FirstOrDefault() : null;
      var remaining = string.IsNullOrWhiteSpace(search) ? allPosts.Skip(1).ToList() : allPosts;

      var pagedPosts = remaining
          .Skip((page - 1) * pageSize)
          .Take(pageSize)
          .ToList();

      ViewBag.Search = search;
      ViewBag.FeaturedPost = featured;
      ViewBag.RemainingPosts = pagedPosts;
      ViewBag.CurrentPage = page;
      ViewBag.TotalPages = (int)Math.Ceiling((double)remaining.Count / pageSize);

      return View(allPosts);
    }
    public async Task<IActionResult> Details(int id)
    {
      var post = await _context.Posts
          .Include(p => p.Images)
          .Include(p => p.Likes)
          .Include(p => p.Comments.Where(c => c.ParentCommentId == null))
              .ThenInclude(c => c.Replies)
          .FirstOrDefaultAsync(p => p.Id == id);

      if (post == null) return NotFound();
      return View(post);
    }

    [Authorize]
    public IActionResult Create()
    {
      return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Post post, List<IFormFile>? imageFiles)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null) return Unauthorized();

      post.Author = user.DisplayName;
      post.UserId = user.Id;
      post.CreatedAt = DateTime.UtcNow;

      ModelState.Remove("Author");
      ModelState.Remove("UserId");

      if (ModelState.IsValid)
      {
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        if (imageFiles != null)
        {
          foreach (var file in imageFiles)
          {
            if (file.Length > 0)
            {
              var url = await _CloudinaryService.UploadAsync(file);
              _context.PostImages.Add(new PostImage { ImageUrl = url, PostId = post.Id });
            }
          }
          await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
      }
      return View(post);
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
      var post = await _context.Posts
          .Include(p => p.Images)
          .FirstOrDefaultAsync(p => p.Id == id);
      if (post == null) return NotFound();

      var user = await _userManager.GetUserAsync(User);
      var isAdmin = User.IsInRole("Admin");

      if (user == null || (post.UserId != user.Id && !isAdmin))
        return Forbid();

      return View(post);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Post post, List<IFormFile>? imageFiles)
    {
      if (id != post.Id) return NotFound();

      var existing = await _context.Posts
          .Include(p => p.Images)
          .FirstOrDefaultAsync(p => p.Id == id);
      if (existing == null) return NotFound();

      var user = await _userManager.GetUserAsync(User);
      var isAdmin = User.IsInRole("Admin");

      if (user == null || (existing.UserId != user.Id && !isAdmin))
        return Forbid();

      existing.Title = post.Title;
      existing.Content = post.Content;

      if (imageFiles != null)
      {
        foreach (var file in imageFiles)
        {
          if (file.Length > 0)
          {
            var url = await _CloudinaryService.UploadAsync(file);
            _context.PostImages.Add(new PostImage { ImageUrl = url, PostId = existing.Id });
          }
        }
      }

      await _context.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
      var post = await _context.Posts
          .Include(p => p.Images)
          .FirstOrDefaultAsync(p => p.Id == id);
      if (post == null) return NotFound();

      var user = await _userManager.GetUserAsync(User);
      var isAdmin = User.IsInRole("Admin");

      if (user == null || (post.UserId != user.Id && !isAdmin))
        return Forbid();

      return View(post);
    }

    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var post = await _context.Posts
          .Include(p => p.Images)
          .FirstOrDefaultAsync(p => p.Id == id);
      if (post == null) return NotFound();

      var user = await _userManager.GetUserAsync(User);
      var isAdmin = User.IsInRole("Admin");

      if (user == null || (post.UserId != user.Id && !isAdmin))
        return Forbid();

      foreach (var image in post.Images)
        await _CloudinaryService.DeleteAsync(image.ImageUrl);

      _context.Posts.Remove(post);
      await _context.SaveChangesAsync();
      return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Like(int id)
    {
      var user = await _userManager.GetUserAsync(User);
      if (user == null) return Unauthorized();

      var existing = await _context.PostLikes
          .FirstOrDefaultAsync(l => l.PostId == id && l.UserId == user.Id);

      if (existing != null)
        _context.PostLikes.Remove(existing);
      else
        _context.PostLikes.Add(new PostLike { PostId = id, UserId = user.Id });

      await _context.SaveChangesAsync();
      return RedirectToAction(nameof(Details), new { id });
    }
  }
}
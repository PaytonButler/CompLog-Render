using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using System.Security.Claims;

namespace BlogApp.Controllers
{
  public class AccountController : Controller
  {
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    {
      _userManager = userManager;
      _signInManager = signInManager;
    }

    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
      if (ModelState.IsValid)
      {
        var user = new AppUser
        {
          UserName = model.Email,
          Email = model.Email,
          DisplayName = model.DisplayName
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
          await _userManager.AddClaimAsync(user, new Claim("DisplayName", user.DisplayName));
          await _signInManager.SignInAsync(user, isPersistent: false);
          return RedirectToAction("Index", "Posts");
        }
        foreach (var error in result.Errors)
          ModelState.AddModelError(string.Empty, error.Description);
      }
      return View(model);
    }

    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
      if (ModelState.IsValid)
      {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
        {
          var existingClaims = await _userManager.GetClaimsAsync(user);
          var existingDisplayName = existingClaims.FirstOrDefault(c => c.Type == "DisplayName");
          if (existingDisplayName != null)
            await _userManager.RemoveClaimAsync(user, existingDisplayName);

          await _userManager.AddClaimAsync(user, new Claim("DisplayName", user.DisplayName));
          await _signInManager.SignInAsync(user, isPersistent: model.RememberMe);
          return RedirectToAction("Index", "Posts");
        }
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
      }
      return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
      await _signInManager.SignOutAsync();
      return RedirectToAction("Index", "Posts");
    }
  }
}
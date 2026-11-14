using MediReserve.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace MediReserve.Controllers;
public class AuthController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    public AuthController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
    { _userManager = userManager; _signInManager = signInManager; }

    [HttpGet] public IActionResult Login() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) { ViewBag.Error = "Please enter a valid email and password."; return View(model); }
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !await _userManager.IsInRoleAsync(user, model.Role))
        { ViewBag.Error = "Account not found for the selected role."; return View(model); }
        var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, false);
        if (!result.Succeeded) { ViewBag.Error = "Invalid email or password."; return View(model); }
        return model.Role == "Pharmacy" ? RedirectToAction("Index", "Pharmacy") : RedirectToAction("Index", "Customer");
    }

    [HttpGet] public IActionResult Register() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role != "Customer" && model.Role != "Pharmacy") ModelState.AddModelError(nameof(model.Role), "Invalid account type.");
        if (!ModelState.IsValid) { ViewBag.Error = "Please check your details. Password must be at least 6 characters."; return View(model); }
        var user = new AppUser { UserName = model.Email, Email = model.Email, FullName = model.FullName, PhoneNumber = model.PhoneNumber };
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded) { ViewBag.Error = string.Join(" ", result.Errors.Select(e => e.Description)); return View(model); }
        await _userManager.AddToRoleAsync(user, model.Role);
        await _signInManager.SignInAsync(user, isPersistent: false);
        return model.Role == "Pharmacy" ? RedirectToAction("Index", "Pharmacy") : RedirectToAction("Index", "Customer");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    { await _signInManager.SignOutAsync(); return RedirectToAction("Index", "Home"); }
}

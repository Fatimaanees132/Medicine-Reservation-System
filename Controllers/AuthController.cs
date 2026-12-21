using MediReserve.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediReserve.Controllers;

public class AuthController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public AuthController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Login(string? role = null)
    {
        ViewBag.SelectedRole = role == "Pharmacy" ? "Pharmacy" : role == "Admin" ? "Admin" : "Customer";
        ViewBag.AllowAdminLogin = role == "Admin";
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
            return User.IsInRole("Pharmacy")
                ? RedirectToAction("Index", "Pharmacy")
                : RedirectToAction("Index", "Customer");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.SelectedRole = model.Role;
            ViewBag.AllowAdminLogin = model.Role == "Admin";
            ViewBag.Error = "Please enter a valid email and password.";
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (model.Role is not ("Customer" or "Pharmacy" or "Admin") || user == null || !await _userManager.IsInRoleAsync(user, model.Role))
        {
            ViewBag.SelectedRole = model.Role;
            ViewBag.AllowAdminLogin = model.Role == "Admin";
            ViewBag.Error = "Account not found for the selected role.";
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ViewBag.SelectedRole = model.Role;
            ViewBag.AllowAdminLogin = model.Role == "Admin";
            ViewBag.Error = "Invalid email or password.";
            return View(model);
        }

        return model.Role switch
        {
            "Admin" => RedirectToAction("Index", "Admin"),
            "Pharmacy" => RedirectToAction("Index", "Pharmacy"),
            _ => RedirectToAction("Index", "Customer")
        };
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
            return User.IsInRole("Pharmacy")
                ? RedirectToAction("Index", "Pharmacy")
                : RedirectToAction("Index", "Customer");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role != "Customer" && model.Role != "Pharmacy")
        {
            ModelState.AddModelError(nameof(model.Role), "Invalid account type.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Error = "Please check your details. Password must be at least 6 characters.";
            return View(model);
        }

        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            PhoneNumber = model.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            ViewBag.Error = string.Join(" ", result.Errors.Select(error => error.Description));
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, model.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            ViewBag.Error = "Unable to assign the selected account role.";
            return View(model);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        return model.Role == "Pharmacy"
            ? RedirectToAction("Index", "Pharmacy")
            : RedirectToAction("Index", "Customer");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}

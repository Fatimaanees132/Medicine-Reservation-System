using MediReserve.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediReserve.Controllers;

public class HomeController : Controller
{
    private readonly UserManager<AppUser> _userManager;

    public HomeController(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
            if (User.IsInRole("Pharmacy")) return RedirectToAction("Index", "Pharmacy");
            if (User.IsInRole("Customer")) return RedirectToAction("Index", "Customer");
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = userId == null ? null : await _userManager.FindByIdAsync(userId);
            ViewBag.DisplayName = user?.FullName ?? User.Identity.Name;
            ViewBag.IsCustomer = User.IsInRole("Customer");
            ViewBag.IsPharmacy = User.IsInRole("Pharmacy");
        }

        return View();
    }

    [Authorize]
    public async Task<IActionResult> About()
    {
        await SetDisplayNameAsync();
        return View();
    }

    [Authorize]
    public async Task<IActionResult> HowItWorks()
    {
        await SetDisplayNameAsync();
        return View();
    }

    private async Task SetDisplayNameAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = userId == null ? null : await _userManager.FindByIdAsync(userId);
        ViewBag.DisplayName = user?.FullName ?? User.Identity?.Name;
        ViewBag.DashboardUrl = User.IsInRole("Pharmacy") ? Url.Action("Index", "Pharmacy") : Url.Action("Index", "Customer");
    }
}

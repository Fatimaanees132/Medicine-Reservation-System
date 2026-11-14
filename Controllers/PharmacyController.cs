using MediReserve.Data;
using MediReserve.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace MediReserve.Controllers;
[Authorize(Roles = "Pharmacy")]
public class PharmacyController : Controller
{
    private readonly ApplicationDbContext _db;
    public PharmacyController(ApplicationDbContext db) { _db = db; }
    public async Task<IActionResult> Index()
    { ViewBag.Medicines = await _db.Medicines.Where(m => m.PharmacyUserId == User.FindFirstValue(ClaimTypes.NameIdentifier)).ToListAsync(); return View(); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Medicine model)
    {
        if (!ModelState.IsValid) { TempData["Message"] = "Please enter valid medicine details."; return RedirectToAction(nameof(Index)); }
        model.PharmacyUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        model.PharmacyName = User.Identity?.Name ?? "Pharmacy";
        _db.Medicines.Add(model); await _db.SaveChangesAsync(); TempData["Message"] = "Medicine added to stock."; return RedirectToAction(nameof(Index));
    }
}

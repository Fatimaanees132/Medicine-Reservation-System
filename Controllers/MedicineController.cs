using MediReserve.Data;
using MediReserve.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MediReserve.Controllers;
public class MedicineController : Controller
{
    private readonly ApplicationDbContext _db;
    public MedicineController(ApplicationDbContext db) { _db = db; }
    public async Task<IActionResult> Search(string? q)
    {
        ViewBag.Query = q ?? string.Empty;
        var results = await _db.Medicines.Where(m => !string.IsNullOrWhiteSpace(q) && m.Name.Contains(q)).Select(m => new MedicineSearchResult { Name=m.Name, Price=m.Price, Quantity=m.Quantity, PharmacyName=m.PharmacyName }).ToListAsync();
        return View(results);
    }
}

using MediReserve.Models;
using MediReserve.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediReserve.Controllers;

[Authorize]
public class MedicineController : Controller
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IPharmacyRepository _pharmacyRepository;
    private readonly UserManager<AppUser> _userManager;

    public MedicineController(
        IMedicineRepository medicineRepository,
        IReservationRepository reservationRepository,
        IPharmacyRepository pharmacyRepository,
        UserManager<AppUser> userManager)
    {
        _medicineRepository = medicineRepository;
        _reservationRepository = reservationRepository;
        _pharmacyRepository = pharmacyRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Search(string? q)
    {
        ViewBag.Query = q ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(q)) HttpContext.Session.SetString("LastMedicineSearch", q.Trim());
        ViewBag.LastSearch = HttpContext.Session.GetString("LastMedicineSearch") ?? string.Empty;
        var currentUser = await _userManager.GetUserAsync(User);
        ViewBag.DisplayName = currentUser?.FullName ?? "User";
        var pharmacies = await _userManager.GetUsersInRoleAsync("Pharmacy");
        ViewBag.PharmacyDisplayNames = pharmacies.ToDictionary(u => u.Email ?? string.Empty, u => u.FullName, StringComparer.OrdinalIgnoreCase);
        var results = await _medicineRepository.SearchAsync(q ?? string.Empty);
        return View(results.ToList());
    }

    [HttpGet]
    public async Task<IActionResult> AjaxSearch(string? q)
    {
        var results = await _medicineRepository.SearchAsync(q ?? string.Empty);
        var pharmacies = await _userManager.GetUsersInRoleAsync("Pharmacy");
        var names = pharmacies.ToDictionary(u => u.Email ?? string.Empty, u => u.FullName, StringComparer.OrdinalIgnoreCase);
        return Json(results.Select(item => new { id = item.Id, name = item.Name, price = item.Price, quantity = item.Quantity, pharmacyName = names.TryGetValue(item.PharmacyName, out var name) ? name : item.PharmacyName }));
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(int medicineId, int quantity = 1)
    {
        var exists = await _pharmacyRepository.HasMedicineAsync(medicineId);
        var medicine = exists ? await _medicineRepository.GetByIdAsync(medicineId) : null;

        if (medicine == null || quantity < 1 || medicine.Quantity < quantity)
        {
            return BadRequest(new { message = "This medicine is currently unavailable." });
        }

        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var customer = await _userManager.FindByIdAsync(customerId);
        var reservation = new Reservation
        {
            MedicineId = medicine.Id,
            CustomerUserId = customerId,
            CustomerName = customer?.FullName ?? User.Identity?.Name ?? "Customer",
            MedicineName = medicine.Name,
            PharmacyName = medicine.PharmacyName,
            Price = medicine.Price,
            Quantity = quantity,
            Status = "Pending"
        };

        var reservationId = await _reservationRepository.CreateWithStockAsync(reservation);

        if (reservationId == 0)
        {
            return BadRequest(new { message = "This medicine is no longer available." });
        }

        CachedMedicineRepository.InvalidateAll();
        return Ok(new { message = "Reservation request sent to the pharmacy. The requested quantity has been reserved." });
    }
}

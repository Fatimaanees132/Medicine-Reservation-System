using MediReserve.Models;
using MediReserve.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using MediReserve.Hubs;

namespace MediReserve.Controllers;

[Authorize(Roles = "Pharmacy")]
public class PharmacyController : Controller
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<ReservationNotificationHub> _notificationHub;

    public PharmacyController(
        IMedicineRepository medicineRepository,
        IReservationRepository reservationRepository,
        UserManager<AppUser> userManager, IHubContext<ReservationNotificationHub> notificationHub)
    {
        _medicineRepository = medicineRepository;
        _reservationRepository = reservationRepository;
        _userManager = userManager;
        _notificationHub = notificationHub;
    }

    public async Task<IActionResult> Index()
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyName = User.Identity?.Name ?? "Pharmacy";
        var user = await _userManager.FindByIdAsync(pharmacyId);

        ViewBag.DisplayName = user?.FullName ?? pharmacyName;
        var reservations = await _reservationRepository.GetByPharmacyAsync(pharmacyName);
        var medicines = await _medicineRepository.GetByPharmacyAsync(pharmacyId);
        ViewBag.Reservations = reservations;
        ViewBag.MedicineCount = medicines.Count;
        ViewBag.NewReservationCount = reservations.Count(r => r.Status == "Pending");
        ViewBag.LowStockCount = medicines.Count(m => m.Quantity < 5);
        ViewBag.LowStockMedicines = medicines.Where(m => m.Quantity < 5).OrderBy(m => m.Quantity).ToList();
        ViewBag.Message = TempData["Message"];

        return View();
    }

    public async Task<IActionResult> Medicines(bool lowStock = false, string? q = null)
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        ViewBag.DisplayName = await GetDisplayNameAsync(pharmacyId);
        var medicines = await _medicineRepository.GetByPharmacyAsync(pharmacyId);
        if (lowStock) medicines = medicines.Where(m => m.Quantity < 5).ToList();
        if (!string.IsNullOrWhiteSpace(q)) medicines = medicines.Where(m => m.Name.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.LowStockOnly = lowStock;
        ViewBag.SearchQuery = q ?? string.Empty;
        return View(medicines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Medicine model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Please enter valid medicine details.";
            return RedirectToAction(nameof(Medicines));
        }

        model.PharmacyUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        model.PharmacyName = User.Identity?.Name ?? "Pharmacy";
        await _medicineRepository.AddAsync(model);
        TempData["Message"] = "Medicine added to stock.";

        return RedirectToAction(nameof(Medicines));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAjax(Medicine model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Please enter valid medicine details." });
        }

        model.PharmacyUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        model.PharmacyName = User.Identity?.Name ?? "Pharmacy";
        model.Id = await _medicineRepository.AddAsync(model);

        return Ok(new
        {
            message = "Medicine added to stock.",
            medicine = new
            {
                id = model.Id,
                name = model.Name,
                price = model.Price,
                quantity = model.Quantity
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> EditMedicine(int id)
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var medicine = await _medicineRepository.GetByIdForPharmacyAsync(id, pharmacyId);

        if (medicine == null)
        {
            return NotFound();
        }

        ViewBag.DisplayName = await GetDisplayNameAsync(pharmacyId);
        return View(medicine);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMedicine(Medicine model)
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        if (!ModelState.IsValid)
        {
            ViewBag.DisplayName = await GetDisplayNameAsync(pharmacyId);
            return View(model);
        }

        var updated = await _medicineRepository.UpdateAsync(model, pharmacyId);

        if (!updated)
        {
            return NotFound();
        }

        TempData["Message"] = "Medicine details updated successfully.";
        return RedirectToAction(nameof(Medicines));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMedicine(int id)
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var deleted = await _medicineRepository.DeleteAsync(id, pharmacyId);

        if (!deleted)
        {
            return BadRequest(new
            {
                message = "This medicine cannot be removed while it has pending or ready reservations."
            });
        }

        return Ok(new { message = "Medicine removed successfully." });
    }

    public async Task<IActionResult> Reservations()
    {
        var pharmacyId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var pharmacyName = User.Identity?.Name ?? "Pharmacy";

        ViewBag.DisplayName = await GetDisplayNameAsync(pharmacyId);
        var reservations = await _reservationRepository.GetByPharmacyAsync(pharmacyName);

        return View(reservations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateReservation(int id, string status)
    {
        if (status != "Ready" && status != "Completed")
        {
            return BadRequest();
        }

        var pharmacyName = User.Identity?.Name ?? "Pharmacy";
        var updated = await _reservationRepository.UpdateStatusAsync(id, pharmacyName, status);

        if (!updated)
        {
            TempData["Message"] = "The reservation could not be updated. Check its current status.";
        }
        else
        {
            var reservation = (await _reservationRepository.GetByPharmacyAsync(pharmacyName)).FirstOrDefault(r => r.Id == id);
            if (reservation != null)
            {
                await _notificationHub.Clients.Group($"customer-{reservation.CustomerUserId}")
                    .SendAsync("ReservationStatusChanged", new { reservationId = id, medicineName = reservation.MedicineName, status, message = status == "Ready" ? $"Your {reservation.MedicineName} reservation is ready for collection." : $"Your {reservation.MedicineName} reservation has been completed." });
            }
            TempData["Message"] = status == "Ready"
                ? "Reservation confirmed. The medicine is ready for collection."
                : "Reservation marked as completed.";
        }

        return RedirectToAction(nameof(Reservations));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var pharmacyName = User.Identity?.Name ?? "Pharmacy";
        var cancelled = await _reservationRepository.CancelByPharmacyAsync(id, pharmacyName);
        if (cancelled) CachedMedicineRepository.InvalidateAll();
        TempData["Message"] = cancelled
            ? "Reservation cancelled. The reserved quantity has been returned to stock."
            : "This reservation can no longer be cancelled.";
        return RedirectToAction(nameof(Reservations));
    }

    private async Task<string> GetDisplayNameAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        return user?.FullName ?? User.Identity?.Name ?? "Pharmacy";
    }
}

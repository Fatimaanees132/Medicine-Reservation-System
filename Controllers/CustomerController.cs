using MediReserve.Models;
using MediReserve.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediReserve.Controllers;

[Authorize(Roles = "Customer")]
public class CustomerController : Controller
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IMedicineRepository _medicineRepository;
    private readonly UserManager<AppUser> _userManager;

    public CustomerController(
        IReservationRepository reservationRepository,
        IMedicineRepository medicineRepository,
        UserManager<AppUser> userManager)
    {
        _reservationRepository = reservationRepository;
        _medicineRepository = medicineRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(customerId);

        ViewBag.DisplayName = user?.FullName ?? User.Identity?.Name;
        ViewBag.Reservations = await _reservationRepository.GetByCustomerAsync(customerId);
        ViewBag.AvailableMedicines = await _medicineRepository.SearchAsync(string.Empty);
        await SetPharmacyDisplayNamesAsync();

        return View();
    }

    public async Task<IActionResult> ActiveReservations()
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reservations = await _reservationRepository.GetByCustomerAsync(customerId);
        var user = await _userManager.FindByIdAsync(customerId);
        ViewBag.DisplayName = user?.FullName ?? "Customer";
        await SetPharmacyDisplayNamesAsync();
        return View(reservations.Where(r => r.Status == "Pending" || r.Status == "Ready").ToList());
    }

    public async Task<IActionResult> PastReservations()
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var reservations = await _reservationRepository.GetByCustomerAsync(customerId);
        var user = await _userManager.FindByIdAsync(customerId);
        ViewBag.DisplayName = user?.FullName ?? "Customer";
        await SetPharmacyDisplayNamesAsync();
        return View(reservations.Where(r => r.Status == "Completed" || r.Status == "Expired" || r.Status == "Cancelled").ToList());
    }

    private async Task SetPharmacyDisplayNamesAsync()
    {
        var pharmacies = await _userManager.GetUsersInRoleAsync("Pharmacy");
        ViewBag.PharmacyDisplayNames = pharmacies.ToDictionary(
            u => u.Email ?? string.Empty,
            u => u.FullName,
            StringComparer.OrdinalIgnoreCase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var cancelled = await _reservationRepository.CancelByCustomerAsync(id, customerId);
        if (cancelled) CachedMedicineRepository.InvalidateAll();
        TempData["Message"] = cancelled
            ? "Reservation cancelled successfully. The reserved quantity has been returned to stock."
            : "This reservation can no longer be cancelled.";
        return RedirectToAction(nameof(ActiveReservations));
    }
}

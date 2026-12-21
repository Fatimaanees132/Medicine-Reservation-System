using MediReserve.Models;
using MediReserve.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediReserve.Controllers;

[Authorize(Policy = "AdminPolicy")]
public class AdminController : Controller
{
    private readonly IRepository<Medicine> _medicineRepository;
    private readonly IRepository<Reservation> _reservationRepository;
    private readonly UserManager<AppUser> _userManager;

    public AdminController(
        IRepository<Medicine> medicineRepository,
        IRepository<Reservation> reservationRepository,
        UserManager<AppUser> userManager)
    {
        _medicineRepository = medicineRepository;
        _reservationRepository = reservationRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _userManager.GetUsersInRoleAsync("Customer");
        var pharmacies = await _userManager.GetUsersInRoleAsync("Pharmacy");
        var medicines = await _medicineRepository.GetAllAsync();
        var reservations = await _reservationRepository.GetAllAsync();

        var model = new AdminDashboardViewModel
        {
            CustomerCount = customers.Count,
            PharmacyCount = pharmacies.Count,
            MedicineCount = medicines.Count,
            ReservationCount = reservations.Count,
            RecentReservations = reservations.OrderByDescending(r => r.CreatedAt).Take(10).ToList()
        };

        return View(model);
    }
}

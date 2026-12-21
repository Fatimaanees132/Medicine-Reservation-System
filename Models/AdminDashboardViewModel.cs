using MediReserve.Models;

namespace MediReserve.Models;

public class AdminDashboardViewModel
{
    public int CustomerCount { get; set; }
    public int PharmacyCount { get; set; }
    public int MedicineCount { get; set; }
    public int ReservationCount { get; set; }
    public IReadOnlyList<Reservation> RecentReservations { get; set; } = Array.Empty<Reservation>();
}

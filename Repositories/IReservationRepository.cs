using MediReserve.Models;

namespace MediReserve.Repositories;

public interface IReservationRepository
{
    Task<int> CreateAsync(Reservation reservation);
    Task<int> CreateWithStockAsync(Reservation reservation);
    Task<IReadOnlyList<Reservation>> GetByCustomerAsync(string customerUserId);
    Task<IReadOnlyList<Reservation>> GetByPharmacyAsync(string pharmacyName);
    Task<bool> UpdateStatusAsync(int id, string pharmacyName, string status);
    Task<bool> CancelByCustomerAsync(int id, string customerUserId);
    Task<bool> CancelByPharmacyAsync(int id, string pharmacyName);
    Task<int> ExpireReservationsAsync(DateTime cutoff);
}

using MediReserve.Models;

namespace MediReserve.Repositories;

public interface IMedicineRepository
{
    Task<IReadOnlyList<MedicineSearchResult>> SearchAsync(string query);
    Task<IReadOnlyList<Medicine>> GetByPharmacyAsync(string pharmacyUserId);
    Task<int> AddAsync(Medicine medicine);
    Task<Medicine?> GetByIdAsync(int id);
    Task<Medicine?> GetByIdForPharmacyAsync(int id, string pharmacyUserId);
    Task<bool> UpdateAsync(Medicine medicine, string pharmacyUserId);
    Task<bool> DeleteAsync(int id, string pharmacyUserId);
}

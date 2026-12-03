using MediReserve.Models;

namespace MediReserve.Repositories;

public class PharmacyRepository : IPharmacyRepository
{
    private readonly IRepository<Medicine> _medicines;
    public PharmacyRepository(IRepository<Medicine> medicines) => _medicines = medicines;
    public async Task<bool> HasMedicineAsync(int medicineId) => await _medicines.GetByIdAsync(medicineId) is not null;
}

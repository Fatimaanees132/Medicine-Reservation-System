namespace MediReserve.Repositories;

public interface IPharmacyRepository
{
    Task<bool> HasMedicineAsync(int medicineId);
}

using Dapper;
using Microsoft.Data.Sqlite;

namespace MediReserve.Repositories;

public class PharmacyRepository : IPharmacyRepository
{
    private readonly string _connectionString;

    public PharmacyRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<bool> HasMedicineAsync(int medicineId)
    {
        const string sql = "SELECT COUNT(1) FROM Medicines WHERE Id = @MedicineId;";

        await using var connection = new SqliteConnection(_connectionString);
        var count = await connection.ExecuteScalarAsync<int>(sql, new { MedicineId = medicineId });
        return count > 0;
    }
}

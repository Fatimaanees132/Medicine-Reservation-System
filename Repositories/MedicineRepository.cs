using Dapper;
using MediReserve.Models;
using Microsoft.Data.Sqlite;

namespace MediReserve.Repositories;

public class MedicineRepository : IMedicineRepository
{
    private readonly string _connectionString;

    public MedicineRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqliteConnection CreateConnection() => new(_connectionString);

    public async Task<IReadOnlyList<MedicineSearchResult>> SearchAsync(string query)
    {
        const string sql = """
            SELECT Id, Name, Price, Quantity, PharmacyName
            FROM Medicines
            WHERE Quantity > 0
              AND (@Query = '' OR Name LIKE '%' || @Query || '%')
            ORDER BY Name;
            """;

        await using var connection = CreateConnection();
        var results = await connection.QueryAsync<MedicineSearchResult>(sql, new { Query = query.Trim() });
        return results.ToList();
    }

    public async Task<IReadOnlyList<Medicine>> GetByPharmacyAsync(string pharmacyUserId)
    {
        const string sql = """
            SELECT Id, Name, Price, Quantity, PharmacyUserId, PharmacyName
            FROM Medicines
            WHERE PharmacyUserId = @PharmacyUserId
            ORDER BY Name;
            """;

        await using var connection = CreateConnection();
        var medicines = await connection.QueryAsync<Medicine>(sql, new { PharmacyUserId = pharmacyUserId });
        return medicines.ToList();
    }

    public async Task<int> AddAsync(Medicine medicine)
    {
        const string sql = """
            INSERT INTO Medicines (Name, Price, Quantity, PharmacyUserId, PharmacyName)
            VALUES (@Name, @Price, @Quantity, @PharmacyUserId, @PharmacyName);
            SELECT last_insert_rowid();
            """;

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, medicine);
    }

    public async Task<Medicine?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Name, Price, Quantity, PharmacyUserId, PharmacyName
            FROM Medicines
            WHERE Id = @Id;
            """;

        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Medicine>(sql, new { Id = id });
    }

    public async Task<Medicine?> GetByIdForPharmacyAsync(int id, string pharmacyUserId)
    {
        const string sql = """
            SELECT Id, Name, Price, Quantity, PharmacyUserId, PharmacyName
            FROM Medicines
            WHERE Id = @Id AND PharmacyUserId = @PharmacyUserId;
            """;

        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Medicine>(
            sql,
            new { Id = id, PharmacyUserId = pharmacyUserId });
    }

    public async Task<bool> UpdateAsync(Medicine medicine, string pharmacyUserId)
    {
        const string sql = """
            UPDATE Medicines
            SET Name = @Name, Price = @Price, Quantity = @Quantity
            WHERE Id = @Id AND PharmacyUserId = @PharmacyUserId;
            """;

        await using var connection = CreateConnection();
        var affectedRows = await connection.ExecuteAsync(
            sql,
            new
            {
                medicine.Id,
                medicine.Name,
                medicine.Price,
                medicine.Quantity,
                PharmacyUserId = pharmacyUserId
            });

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id, string pharmacyUserId)
    {
        const string sql = """
            DELETE FROM Medicines
            WHERE Id = @Id
              AND PharmacyUserId = @PharmacyUserId
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM Reservations
                  WHERE Reservations.MedicineId = Medicines.Id
                    AND Reservations.Status IN ('Pending', 'Ready')
              );
            """;

        await using var connection = CreateConnection();
        var affectedRows = await connection.ExecuteAsync(
            sql,
            new { Id = id, PharmacyUserId = pharmacyUserId });

        return affectedRows > 0;
    }
}

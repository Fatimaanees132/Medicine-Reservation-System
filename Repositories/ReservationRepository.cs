using Dapper;
using MediReserve.Models;
using Microsoft.Data.Sqlite;

namespace MediReserve.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly string _connectionString;

    public ReservationRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqliteConnection CreateConnection() => new(_connectionString);

    public async Task<int> CreateAsync(Reservation reservation)
    {
        const string sql = """
            INSERT INTO Reservations
                (MedicineId, CustomerUserId, CustomerName, MedicineName,
                 PharmacyName, Price, Quantity, Status, CreatedAt)
            VALUES
                (@MedicineId, @CustomerUserId, @CustomerName, @MedicineName,
                 @PharmacyName, @Price, @Quantity, @Status, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, reservation);
    }

    public async Task<int> CreateWithStockAsync(Reservation reservation)
    {
        const string decreaseStockSql = """
            UPDATE Medicines
            SET Quantity = Quantity - @Quantity
            WHERE Id = @MedicineId AND Quantity >= @Quantity;
            """;

        const string insertReservationSql = """
            INSERT INTO Reservations
                (MedicineId, CustomerUserId, CustomerName, MedicineName,
                 PharmacyName, Price, Quantity, Status, CreatedAt)
            VALUES
                (@MedicineId, @CustomerUserId, @CustomerName, @MedicineName,
                 @PharmacyName, @Price, @Quantity, @Status, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        var updatedRows = await connection.ExecuteAsync(
            decreaseStockSql,
            new { reservation.MedicineId, reservation.Quantity },
            transaction);

        if (updatedRows == 0)
        {
            await transaction.RollbackAsync();
            return 0;
        }

        var reservationId = await connection.ExecuteScalarAsync<int>(
            insertReservationSql,
            reservation,
            transaction);

        await transaction.CommitAsync();
        return reservationId;
    }

    public async Task<IReadOnlyList<Reservation>> GetByCustomerAsync(string customerUserId)
    {
        const string sql = """
            SELECT * FROM Reservations
            WHERE CustomerUserId = @CustomerUserId
            ORDER BY CreatedAt DESC;
            """;

        await using var connection = CreateConnection();
        var reservations = await connection.QueryAsync<Reservation>(sql, new { CustomerUserId = customerUserId });
        return reservations.ToList();
    }

    public async Task<IReadOnlyList<Reservation>> GetByPharmacyAsync(string pharmacyName)
    {
        const string sql = """
            SELECT * FROM Reservations
            WHERE PharmacyName = @PharmacyName
            ORDER BY CreatedAt DESC;
            """;

        await using var connection = CreateConnection();
        var reservations = await connection.QueryAsync<Reservation>(sql, new { PharmacyName = pharmacyName });
        return reservations.ToList();
    }

    public async Task<bool> UpdateStatusAsync(int id, string pharmacyName, string status)
    {
        const string sql = """
            UPDATE Reservations
            SET Status = @Status
            WHERE Id = @Id
              AND PharmacyName = @PharmacyName
              AND Status = @ExpectedStatus;
            """;

        var expectedStatus = status == "Ready" ? "Pending" : "Ready";

        await using var connection = CreateConnection();
        var affectedRows = await connection.ExecuteAsync(
            sql,
            new
            {
                Id = id,
                PharmacyName = pharmacyName,
                Status = status,
                ExpectedStatus = expectedStatus
            });

        return affectedRows > 0;
    }

    public Task<bool> CancelByCustomerAsync(int id, string customerUserId) =>
        CancelAndRestoreStockAsync(id, "CustomerUserId", customerUserId);

    public Task<bool> CancelByPharmacyAsync(int id, string pharmacyName) =>
        CancelAndRestoreStockAsync(id, "PharmacyName", pharmacyName);

    private async Task<bool> CancelAndRestoreStockAsync(int id, string ownerColumn, string ownerValue)
    {
        // ownerColumn is selected only by the two methods above, never from user input.
        var sql = $"""
            SELECT Id, MedicineId, Quantity
            FROM Reservations
            WHERE Id = @Id AND {ownerColumn} = @OwnerValue
              AND Status IN ('Pending', 'Ready');
            """;
        const string markCancelledSql = """
            UPDATE Reservations SET Status = 'Cancelled'
            WHERE Id = @Id AND Status IN ('Pending', 'Ready');
            """;
        const string restoreStockSql = """
            UPDATE Medicines SET Quantity = Quantity + @Quantity
            WHERE Id = @MedicineId;
            """;

        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var reservation = await connection.QuerySingleOrDefaultAsync<Reservation>(
            sql, new { Id = id, OwnerValue = ownerValue }, transaction);
        if (reservation == null)
        {
            await transaction.RollbackAsync();
            return false;
        }

        var changed = await connection.ExecuteAsync(markCancelledSql, new { Id = id }, transaction);
        if (changed != 1)
        {
            await transaction.RollbackAsync();
            return false;
        }

        await connection.ExecuteAsync(restoreStockSql,
            new { reservation.MedicineId, reservation.Quantity }, transaction);
        await transaction.CommitAsync();
        return true;
    }

    public async Task<int> ExpireReservationsAsync(DateTime cutoff)
    {
        const string findExpiredSql = """
            SELECT Id, MedicineId, Quantity
            FROM Reservations
            WHERE Status IN ('Pending', 'Ready')
              AND julianday(CreatedAt) <= julianday(@Cutoff);
            """;

        const string markExpiredSql = """
            UPDATE Reservations
            SET Status = 'Expired'
            WHERE Id = @Id AND Status IN ('Pending', 'Ready');
            """;

        const string restoreStockSql = """
            UPDATE Medicines
            SET Quantity = Quantity + @Quantity
            WHERE Id = @MedicineId;
            """;

        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        var expiredRows = await connection.QueryAsync<dynamic>(
            findExpiredSql,
            new { Cutoff = cutoff },
            transaction);

        var expired = expiredRows
            .Select(row => (Id: Convert.ToInt32(row.Id), MedicineId: Convert.ToInt32(row.MedicineId), Quantity: Convert.ToInt32(row.Quantity)))
            .ToList();

        var restoredCount = 0;

        foreach (var reservation in expired)
        {
            var updatedRows = await connection.ExecuteAsync(
                markExpiredSql,
                new { reservation.Id },
                transaction);

            if (updatedRows == 1)
            {
                await connection.ExecuteAsync(
                    restoreStockSql,
                    new { reservation.MedicineId, reservation.Quantity },
                    transaction);

                restoredCount++;
            }
        }

        await transaction.CommitAsync();
        return restoredCount;
    }
}

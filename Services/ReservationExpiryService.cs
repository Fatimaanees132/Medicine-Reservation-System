using MediReserve.Repositories;

namespace MediReserve.Services;

public class ReservationExpiryService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReservationExpiryService> _logger;

    public ReservationExpiryService(
        IServiceScopeFactory scopeFactory,
        ILogger<ReservationExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var reservationRepository = scope.ServiceProvider
                    .GetRequiredService<IReservationRepository>();

                var restored = await reservationRepository.ExpireReservationsAsync(
                    DateTime.UtcNow.AddHours(-24));

                if (restored > 0)
                {
                    CachedMedicineRepository.InvalidateAll();
                    _logger.LogInformation(
                        "{Count} expired reservation(s) returned to stock.",
                        restored);
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Error while expiring old reservations.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}

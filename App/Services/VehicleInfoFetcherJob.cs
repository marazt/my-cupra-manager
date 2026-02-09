using CronScheduler.Extensions.Scheduler;
using Management.Services;

namespace App.Services;

public class VehicleInfoFetcherJob : IScheduledJob
{
    public static string CronSchedule => "0 10 * * *"; // Runs every day at 10:00 AM (server time).

    private readonly ILogger<VehicleInfoFetcherJob> _logger;
    private readonly IServiceProvider _services;

    public VehicleInfoFetcherJob(ILogger<VehicleInfoFetcherJob> logger, IServiceProvider services)
    {
        _logger = logger;
        _services = services;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("VehicleInfoFetcherJob started.");
        try
        {
            using (var scope = _services.CreateScope())
            {
                var syncService =
                    scope.ServiceProvider
                        .GetRequiredService<ISyncService>();

                var vehicleInfos = await syncService.GetVehicleInfos();
                await syncService.StoreVehicleInfos(vehicleInfos);
            }

            _logger.LogInformation("VehicleInfoFetcherJob finished.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "VehicleInfoFetcherJob failed. {Ex}", ex.Message);
        }
    }

    public string Name { get; } = nameof(VehicleInfoFetcherJob);
}

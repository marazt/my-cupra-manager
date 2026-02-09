using CronScheduler.Extensions.Scheduler;
using Management.Services;

namespace App.Services;

public class VehicleLocationFetcherJob : IScheduledJob
{
    public static string CronSchedule => "0 * * * *"; // each hour

    private readonly ILogger<VehicleLocationFetcherJob> _logger;
    private readonly IServiceProvider _services;

    public VehicleLocationFetcherJob(ILogger<VehicleLocationFetcherJob> logger, IServiceProvider services)
    {
        _logger = logger;
        _services = services;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("LocationFetcherJob started.");
        try
        {
            using (var scope = _services.CreateScope())
            {
                var syncService =
                    scope.ServiceProvider
                        .GetRequiredService<ISyncService>();

                var vehicleLocations = await syncService.GetVehicleLocations();
                await syncService.StoreVehicleLocations(vehicleLocations);
            }

            _logger.LogInformation("LocationFetcherJob finished.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "LocationFetcherJob failed. {Ex}", ex.Message);
        }
    }

    public string Name { get; } = nameof(VehicleLocationFetcherJob);
}

using Core.Utils;
using CronScheduler.Extensions.Scheduler;
using Management.Services;

namespace App.Services;

public class TripsFetcherJob : IScheduledJob
{
    public static string CronSchedule => "0 11 * * *"; // Runs every day at 11:00 AM (server time).

    private readonly ILogger<TripsFetcherJob> _logger;
    private readonly IServiceProvider _services;

    public TripsFetcherJob(ILogger<TripsFetcherJob> logger, IServiceProvider services)
    {
        _logger = logger;
        _services = services;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("TripsFetcherJob started.");
        try
        {
            using (var scope = _services.CreateScope())
            {
                var syncService =
                    scope.ServiceProvider
                        .GetRequiredService<ISyncService>();

                await syncService.SyncAllData(to: DateTime.Now.StartOfDay());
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

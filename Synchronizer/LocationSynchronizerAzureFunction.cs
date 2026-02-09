using Client;
using Management.Dtos;
using Management.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Synchronizer;

public class LocationSynchronizerAzureFunction
{
    private readonly ILogger<LocationSynchronizerAzureFunction> _logger;

    public LocationSynchronizerAzureFunction(ILogger<LocationSynchronizerAzureFunction> logger)
    {
        _logger = logger;
    }

    [Function("LocationSynchronizerFunction")]
    public async Task Run([TimerTrigger("0 */15 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation($"Location synchronizer function executed at: {DateTime.UtcNow}");

        await Synchronize();
    }

    private async Task Synchronize()
    {
        _logger.LogInformation("Initializing.");
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, true)
            .AddEnvironmentVariables()
            .Build();

        try
        {
            using var factory = LoggerFactory.Create(builder =>
            {
                builder
                    .AddConfiguration(configuration.GetSection("Logging"))
                    .AddConsole();
            });

            var autoMapperConfigurationService = new AutoMapperConfigurationService();
            var mapper = autoMapperConfigurationService.ConfigureAndGetMapper();
            var dbContextOptionsBuilder = new DbContextOptionsBuilder<ManagementDbContext>()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            await using var dbContext = new ManagementDbContext(dbContextOptionsBuilder.Options);

            var appConfig = configuration.GetSection("AppConfig").Get<AppConfigDto>()!;
            var oAuthSession = new OAuthSession(new MyCupraCredentialsDto
            {
                MyCupraUsername = appConfig.MyCupraUsername,
                MyCupraPassword = appConfig.MyCupraPassword,
            });
            var myCupraApiClient = new MyCupraApiClient(oAuthSession, factory.CreateLogger<MyCupraApiClient>());

            var syncService = new SyncService(
                mapper,
                dbContext,
                myCupraApiClient,
                appConfig,
                factory.CreateLogger<SyncService>()
            );

            _logger.LogInformation("Synchronizing vehicle locations.");
            var vehicleLocations = await syncService.GetVehicleLocations();
            await syncService.StoreVehicleLocations(vehicleLocations);
            _logger.LogInformation("Vehicle locations synchronized.");


            _logger.LogInformation("Done.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during synchronization.");
        }
    }
}

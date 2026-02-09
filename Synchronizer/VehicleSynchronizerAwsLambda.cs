using Amazon.Lambda.Core;
using Client;
using Management.Dtos;
using Management.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Synchronizer;

public class VehicleSynchronizerAwsLambda
{
    public async Task FunctionHandler(ILambdaContext context)
    {
        context.Logger.LogInformation($"Vehicle synchronizer function executed at: {DateTime.UtcNow}.");

        await Synchronize(context);
    }

    private async Task Synchronize(ILambdaContext context)
    {
        var logger = context.Logger;
        logger.LogInformation("Initializing.");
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

            logger.LogInformation("Synchronizing vehicle info.");
            var vehicleInfos = await syncService.GetVehicleInfos();
            await syncService.StoreVehicleInfos(vehicleInfos);
            logger.LogInformation("Vehicle info synchronized.");

            logger.LogInformation("Synchronizing vehicle trips.");
            var trips = await syncService.GetTrips();
            await syncService.StoreTrips(trips);
            logger.LogInformation("Vehicle trips synchronized.");

            logger.LogInformation("Done.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during synchronization.");
        }
    }
}

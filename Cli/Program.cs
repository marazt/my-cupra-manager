using Client;
using Management.Dtos;
using Management.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Persistence;

namespace Cli;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", true, true)
            .AddEnvironmentVariables()
            .Build();


        using var factory = LoggerFactory.Create(builder =>
        {
            builder
                .AddConfiguration(configuration.GetSection("Logging"))
                .AddConsole();
        });

        var logger = factory.CreateLogger("Cli");

        var autoMapperConfigurationService = new AutoMapperConfigurationService();
        var mapper = autoMapperConfigurationService.ConfigureAndGetMapper();
        var dbContextOptionsBuilder = new DbContextOptionsBuilder<ManagementDbContext>()
            .UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        await using var dbContext = new ManagementDbContext(dbContextOptionsBuilder.Options);

        logger.LogInformation("Starting CLI application");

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

        var vehicleInfos = await syncService.GetVehicleInfos();
        await syncService.StoreVehicleInfos(vehicleInfos);

        var vehicleLocations = await syncService.GetVehicleLocations();
        await syncService.StoreVehicleLocations(vehicleLocations);

        var trips = await syncService.GetTrips();
        await syncService.StoreTrips(trips);

        //
        var vin = "VSSZZZKL3SR047450";
        var vehicleService = new VehicleService(mapper, dbContext, factory.CreateLogger<VehicleService>());
        var storedVehicle = await vehicleService.GetVehicle(vin);
        storedVehicle = await vehicleService.GetVehicle(storedVehicle.Id);

        logger.LogInformation("Stored vehicle: {0}", storedVehicle);

        var tripService = new TripService(mapper, dbContext, factory.CreateLogger<TripService>());
        var storedTrips = await tripService.GetTrips(storedVehicle.Id, null, null);
        var firstTrip = storedTrips.Items.First();
        firstTrip.Description = "Updated description";
        var updatedTrip = await tripService.UpdateTrip(firstTrip);
        updatedTrip = await tripService.GetTrip(firstTrip.Id);

        logger.LogInformation("Updated trip: {0}", updatedTrip);

        var locationService = new LocationService(mapper, dbContext, factory.CreateLogger<LocationService>());
        var storedVehicleLocations = await locationService.GetLocations(storedVehicle.Id);

        logger.LogInformation("Stored vehicle locations: {0}", storedVehicleLocations);

        var updateService = new UpdateService(mapper, dbContext, factory.CreateLogger<UpdateService>());
        var updates = await updateService.GetUpdates();

        logger.LogInformation("Updates: {0}", updates);
    }
}

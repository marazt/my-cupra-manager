using App.Extensions;
using App.Logging;
using App.Services;
using Client;
using Management.Services;
using Serilog.Core;

namespace App;

public static class DIConfiguration
{
    public static WebApplicationBuilder ConfigureDI(this WebApplicationBuilder builder)
    {
        builder.Services.AddMemoryCache();
        builder.Services.AddPersistence(builder.Configuration, builder.Environment.IsDevelopment());
        builder.Services.AddMapping();

        builder.ConfigureSingleton();
        builder.ConfigureScoped();
        builder.ConfigureJobs();

        return builder;
    }

    private static void ConfigureSingleton(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IOAuthSession, OAuthSession>();
        builder.Services.AddSingleton<IMyCupraApiClient, MyCupraApiClient>();
        builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        builder.Services.AddSingleton<IVersionInfoProvider, VersionInfoProvider>();
        builder.Services.AddSingleton<INotificationsProvider, NotificationsProvider>();
        builder.Services.AddSingleton<IMemoryCacheSink, MemoryCacheSink>();
    }

    private static void ConfigureScoped(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<ILocationService, LocationService>();
        builder.Services.AddScoped<ISyncService, SyncService>();
        builder.Services.AddScoped<ITripService, TripService>();
        builder.Services.AddScoped<IUpdateService, UpdateService>();
        builder.Services.AddScoped<IVehicleService, VehicleService>();
        builder.Services.AddScoped<IServiceActionService, ServiceActionService>();
    }

    private static void ConfigureJobs(this WebApplicationBuilder appBuilder)
    {
        appBuilder.Services.AddScheduler(scheduleBuilder =>
        {
            scheduleBuilder.AddJob<VehicleLocationFetcherJob>(configure: (options) => { options.CronSchedule = VehicleLocationFetcherJob.CronSchedule; });

            scheduleBuilder.AddJob<VehicleInfoFetcherJob>(configure: (options) => { options.CronSchedule = VehicleInfoFetcherJob.CronSchedule; });

            scheduleBuilder.AddJob<TripsFetcherJob>(configure: (options) => { options.CronSchedule = TripsFetcherJob.CronSchedule; });

            scheduleBuilder.AddUnobservedTaskExceptionHandler(sp =>
            {
                var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("CronJobs");
                return (sender, args) =>
                {
                    logger?.LogError(args.Exception?.Message);
                    args.SetObserved();
                };
            });
        });
    }
}

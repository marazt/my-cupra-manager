using Management.Services;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace App.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services,
        IConfiguration configuration,
        bool sensitiveDataLoggingEnabled,
        string connectionStringName = "DefaultConnection")
    {
        return services.AddPersistence(configuration.GetConnectionString(connectionStringName) ?? "", sensitiveDataLoggingEnabled);
    }

    public static IServiceCollection AddPersistence(this IServiceCollection services,
        string connectionString,
        bool sensitiveDataLoggingEnabled = false)
    {
        services.AddDbContext<IManagementDbContext, ManagementDbContext>(options =>
        {
            options.UseSqlite(connectionString, option => { });
            options.EnableSensitiveDataLogging(sensitiveDataLoggingEnabled);
            options.UseProjectables();
        });

        return services;
    }

    public static IServiceCollection AddMapping(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ProfileConfigurations));
        return services;
    }
}

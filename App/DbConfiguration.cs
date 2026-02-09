using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Persistence;

namespace App;

public static class DbConfiguration
{
    public static async Task<WebApplication> ConfigureDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ManagementDbContext>();

        var logger = services.GetRequiredService<ILogger<Program>>();

        var migrations = (await context.Database.GetAppliedMigrationsAsync()).ToList();

        logger.LogInformation("Database migration check.");

        if (migrations.Count == 0)
            logger.LogInformation("Empty database, applying initial migration.");
        else
            logger.LogInformation("Currently applied migrations: {Migrations}", JsonConvert.SerializeObject(migrations));

        await context.Database.MigrateAsync();

        logger.LogInformation("Migrations applied.");
        migrations = (await context.Database.GetAppliedMigrationsAsync()).ToList();
        logger.LogInformation("Currently applied migrations: {Migrations}", JsonConvert.SerializeObject(migrations));

        return app;
    }
}

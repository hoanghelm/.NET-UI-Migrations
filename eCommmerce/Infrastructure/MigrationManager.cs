using eCommmerce.DataAccess.EF.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace eCommmerce.Infrastructure;

public static class MigrationManager
{
    public static async Task MigrateAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        try
        {
            var dbExists = await context.Database.GetService<IRelationalDatabaseCreator>().ExistsAsync();

            if (!dbExists)
            {
                logger.LogInformation("Database does not exist. Creating via migrations...");
                await context.Database.MigrateAsync();
                logger.LogInformation("Database created and all migrations applied.");
                return;
            }

            var hasMigrationsTable = await HasMigrationsTableAsync(context);

            if (!hasMigrationsTable)
            {
                logger.LogWarning("Database exists but has no migrations history. Was created with EnsureCreated. Recreating with migrations...");
                await context.Database.EnsureDeletedAsync();
                await context.Database.MigrateAsync();
                logger.LogInformation("Database recreated with migrations successfully.");
                return;
            }

            var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();

            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations: {Migrations}",
                    pendingMigrations.Count, string.Join(", ", pendingMigrations));
                await context.Database.MigrateAsync();
                logger.LogInformation("All migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("Database is up to date. No pending migrations.");
            }

            var applied = await context.Database.GetAppliedMigrationsAsync();
            logger.LogInformation("Total applied migrations: {Count}", applied.Count());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration failed. Falling back to EnsureCreated.");
            await context.Database.EnsureCreatedAsync();
        }
    }

    private static async Task<bool> HasMigrationsTableAsync(AppDbContext context)
    {
        try
        {
            _ = await context.Database.GetAppliedMigrationsAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }
}

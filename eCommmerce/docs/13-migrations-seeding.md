# Topics 13: Migrations & Data Seeding

[← Previous: Unit of Work](./12-unit-of-work.md) | [Back to Index](./README.md) | [Next: Dependency Injection →](./14-dependency-injection.md)

---

## What Are Migrations?

Migrations are version control for your database schema. Every time you change an entity or configuration, you create a migration -- a C# file that describes what changed. EF Core can then apply those changes to any database.

Think of it like git commits, but for your database structure.

## Common Migration Commands

```bash
# Create a new migration after changing entities/configurations
dotnet ef migrations add AddProductTable \
  --project eCommmerce.DataAccess.EF \
  --startup-project eCommmerce

# Apply all pending migrations to the database
dotnet ef database update \
  --project eCommmerce.DataAccess.EF \
  --startup-project eCommmerce

# Remove the last migration (if not yet applied)
dotnet ef migrations remove \
  --project eCommmerce.DataAccess.EF \
  --startup-project eCommmerce

# Generate a SQL script instead of applying directly
dotnet ef migrations script \
  --project eCommmerce.DataAccess.EF \
  --startup-project eCommmerce
```

The `--project` flag points to where DbContext lives. The `--startup-project` points to the web app (where connection string is configured).

## Auto-Migration on Startup

This project doesn't make you run migration commands manually during development. The `MigrationManager` runs automatically when the app starts:

```csharp
public static class MigrationManager
{
    public static async Task MigrateAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        try
        {
            var dbExists = await context.Database
                .GetService<IRelationalDatabaseCreator>().ExistsAsync();

            if (!dbExists)
            {
                logger.LogInformation("Database does not exist. Creating via migrations...");
                await context.Database.MigrateAsync();
                return;
            }

            var pendingMigrations = (await context.Database
                .GetPendingMigrationsAsync()).ToList();

            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations...",
                    pendingMigrations.Count);
                await context.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration failed. Falling back to EnsureCreated.");
            await context.Database.EnsureCreatedAsync();
        }
    }
}
```

See: `../../eCommmerce/Infrastructure/MigrationManager.cs`

It handles three scenarios:
1. **No database** -- creates it from scratch using all migrations
2. **Database exists with pending migrations** -- applies only the new ones
3. **Migration fails** -- falls back to `EnsureCreated` so the app can still start

Called from `Program.cs` right after building the app:

```csharp
var app = builder.Build();
await MigrationManager.MigrateAsync(app);
```

## Data Seeding

An empty database isn't very useful. The `DataSeeder` populates initial data -- roles, permissions, users, categories, and sample products:

```csharp
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedRolesAsync(context);
        await SeedPermissionsAsync(context);
        await SeedRolePermissionsAsync(context);
        await SeedUsersAsync(context);
        await SeedCategoriesAsync(context);
        await SeedProductsAsync(context);
    }
}
```

See: `../../eCommmerce.DataAccess.EF/Seeders/DataSeeder.cs`

Each seed method checks if data already exists before inserting:

```csharp
private static async Task SeedRolesAsync(AppDbContext context)
{
    if (await context.Roles.AnyAsync()) return;

    var roles = new List<Role>
    {
        new() { Id = AdminRoleId, Name = "Admin", Description = "System administrator with full access" },
        new() { Id = ManagerRoleId, Name = "Manager", Description = "Manager who can approve orders" },
        new() { Id = WarehouseRoleId, Name = "Warehouse", Description = "Warehouse staff who can verify orders" },
        new() { Id = UserRoleId, Name = "User", Description = "Regular user who can browse and purchase" }
    };

    await context.Roles.AddRangeAsync(roles);
    await context.SaveChangesAsync();
}
```

Fixed GUIDs are used so relationships are predictable and consistent across environments.

## What Gets Seeded

| Data | Purpose |
|------|---------|
| **4 Roles** | Admin, Manager, Warehouse, User |
| **12 Permissions** | product-view, product-create, order-verify, order-approve, etc. |
| **Role-Permission mappings** | Admin gets all, Manager gets product + order management, etc. |
| **5 Users** | One per role, with hashed passwords |
| **3 Categories** | Electronics, Office Supplies, Accessories |
| **8 Products** | Sample products with prices and stock quantities |

## Controlling Seeding

Seeding is controlled by a flag in `appsettings.json`:

```json
{
  "App": {
    "EnableSeedData": false
  }
}
```

And checked in `Program.cs`:

```csharp
var enableSeed = app.Configuration.GetValue<bool>("App:EnableSeedData");
if (enableSeed)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(context);
}
```

Set it to `true` in development, `false` in production. Simple.

---

[← Previous: Unit of Work](./12-unit-of-work.md) | [Back to Index](./README.md) | [Next: Dependency Injection →](./14-dependency-injection.md)

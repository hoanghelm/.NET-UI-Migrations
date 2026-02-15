[← Previous: Topic 31](./31-email-notifications.md) | [Back to Index](./README.md) | [Next: Topic 33 →](./33-logging-best-practices.md)

# Topics 32: Configuration Management

Hardcoding connection strings, feature flags, and API keys in your code is a recipe for disaster. .NET Core has a layered configuration system that lets you define defaults and override them per environment.

## How Configuration Layering Works

.NET Core loads settings files in order. Later files override earlier ones:

1. `appsettings.json` -- base defaults (always loaded)
2. `appsettings.{Environment}.json` -- environment-specific overrides
3. Environment variables
4. Command-line arguments

If the same key exists in multiple sources, the last one wins.

## Base Configuration

See: `../appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce_demo;Username=postgres;Password=postgres"
  },
  "App": {
    "Name": "eCommerce Demo",
    "EnableSwagger": false,
    "EnableSeedData": false,
    "RateLimiting": {
      "MaxRequestsPerMinute": 100,
      "Enabled": true
    },
    "StaticFileCache": {
      "MaxAgeSeconds": 604800
    }
  },
  "Email": {
    "Provider": "Logger",
    "From": "noreply@ecommerce-demo.com"
  }
}
```

Sensible defaults. Swagger off, seed data off, rate limiting on.

## Development Overrides

See: `../appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce_dev;Username=postgres;Password=postgres"
  },
  "App": {
    "EnableSwagger": true,
    "EnableSeedData": true,
    "RateLimiting": { "Enabled": false }
  }
}
```

Different database, verbose logging, Swagger enabled, seed data on, rate limiting off. Everything you need for local development.

## Production Overrides

See: `../appsettings.Production.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error"
    }
  },
  "App": {
    "EnableSwagger": false,
    "EnableSeedData": false,
    "RateLimiting": {
      "MaxRequestsPerMinute": 60,
      "Enabled": true
    },
    "StaticFileCache": {
      "MaxAgeSeconds": 2592000
    }
  },
  "Email": {
    "Provider": "Smtp",
    "SmtpHost": "smtp.example.com"
  }
}
```

Minimal logging, no Swagger, no seed data, stricter rate limits, longer cache times, real SMTP. Production is locked down.

## Feature Flags Pattern

Our project uses boolean config values as feature flags:

```csharp
var enableSwagger = builder.Configuration.GetValue<bool>("App:EnableSwagger");
if (enableSwagger)
{
    builder.Services.AddSwaggerGen(...);
}

var enableSeed = app.Configuration.GetValue<bool>("App:EnableSeedData");
if (enableSeed)
{
    await DataSeeder.SeedAsync(context);
}

var rateLimitEnabled = app.Configuration.GetValue<bool>("App:RateLimiting:Enabled", true);
if (rateLimitEnabled)
{
    app.UseMiddleware<RateLimitingMiddleware>();
}
```

This gives you fine-grained control over what runs in each environment. You can even flip features on/off without redeploying -- just change the config and restart.

## ASPNETCORE_ENVIRONMENT Variable

The environment is determined by the `ASPNETCORE_ENVIRONMENT` variable. In `launchSettings.json`:

```json
"environmentVariables": {
    "ASPNETCORE_ENVIRONMENT": "Development"
}
```

Common values: `Development`, `Staging`, `Production`. This drives which `appsettings.{Environment}.json` file gets loaded.

In production, you would set this via the hosting platform (Azure, Docker, IIS), not in the code.

## Reading Configuration in Code

For simple values:
```csharp
var pageSize = builder.Configuration.GetValue<int>("App:DefaultPageSize");
```

For complex sections, use the Options pattern with `IOptions<T>`:
```csharp
// Define a class matching the config shape
public class RateLimitingOptions
{
    public int MaxRequestsPerMinute { get; set; }
    public bool Enabled { get; set; }
}

// Register in Program.cs
builder.Services.Configure<RateLimitingOptions>(
    builder.Configuration.GetSection("App:RateLimiting"));

// Inject in a service
public class MyMiddleware
{
    private readonly RateLimitingOptions _options;
    public MyMiddleware(IOptions<RateLimitingOptions> options)
    {
        _options = options.Value;
    }
}
```

The Options pattern gives you strongly-typed access and keeps your classes clean.

## What Not to Put in appsettings

Never commit real secrets (production passwords, API keys) to source control. Use environment variables or a secrets manager for those. The production config in this project has placeholder passwords for demonstration only.

---

[← Previous: Topic 31](./31-email-notifications.md) | [Back to Index](./README.md) | [Next: Topic 33 →](./33-logging-best-practices.md)

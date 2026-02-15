# Topics 2: Setting Up Your Project

[← Previous: Introduction](./01-introduction.md) | [Back to Index](./README.md) | [Next: Project Structure →](./03-project-structure.md)

---

## Target Framework & Packages

This project targets **.NET 8.0**. From `eCommmerce.csproj`:

```xml
<TargetFramework>net8.0</TargetFramework>
<Nullable>enable</Nullable>
<ImplicitUsings>enable</ImplicitUsings>
```

Key packages used:
- `Swashbuckle.AspNetCore` (6.5.0) -- Swagger/OpenAPI support
- `Microsoft.EntityFrameworkCore.Design` (8.0.11) -- EF Core tooling
- `Npgsql.EntityFrameworkCore.PostgreSQL` (8.0.11) -- PostgreSQL provider

See: `../eCommmerce.csproj`

## Creating the Project (Visual Studio)

1. Open Visual Studio → **Create a new project**
2. Search for **ASP.NET Core Web App (Model-View-Controller)**
3. Name it, pick a location, click **Next**
4. Select **.NET 8.0**, check **Configure for HTTPS**, click **Create**

That gives you the web project. Now add the class libraries:

1. Right-click the solution → **Add → New Project**
2. Pick **Class Library**, name it (e.g., `eCommmerce.DataAccess.EF`)
3. Repeat for `eCommmerce.BusinessLogics.EF` and `eCommmerce.Common`

## Project References

Each project references only what it needs. Here's how the dependencies look:

**eCommmerce (Web)** references:
```xml
<ProjectReference Include="..\eCommmerce.BusinessLogics.EF\eCommmerce.BusinessLogics.EF.csproj" />
<ProjectReference Include="..\eCommmerce.Common\eCommmerce.Common.csproj" />
```

**eCommmerce.BusinessLogics.EF** references:
```xml
<ProjectReference Include="..\eCommmerce.DataAccess.EF\eCommmerce.DataAccess.EF.csproj" />
<ProjectReference Include="..\eCommmerce.Common\eCommmerce.Common.csproj" />
```

**eCommmerce.DataAccess.EF** references:
```xml
<ProjectReference Include="..\eCommmerce.Common\eCommmerce.Common.csproj" />
```

**eCommmerce.Common** references nothing -- it's the foundation.

## Launch Profiles

The file `Properties/launchSettings.json` controls how the app starts in development:

```json
"profiles": {
    "http": {
        "applicationUrl": "http://localhost:5292",
        "environmentVariables": {
            "ASPNETCORE_ENVIRONMENT": "Development"
        }
    },
    "https": {
        "applicationUrl": "https://localhost:7264;http://localhost:5292",
        "environmentVariables": {
            "ASPNETCORE_ENVIRONMENT": "Development"
        }
    }
}
```

- **http** profile runs on port 5292
- **https** profile runs on port 7264 (SSL) and 5292 (fallback)
- `ASPNETCORE_ENVIRONMENT` tells the app which config to load (`appsettings.Development.json`)

See: `../Properties/launchSettings.json`

## What Program.cs Does

`Program.cs` is the entry point -- it configures services and the HTTP pipeline. Here's the structure:

```csharp
var builder = WebApplication.CreateBuilder(args);

// 1. Register services (dependency injection)
builder.Services.AddBusinessLogicsEF(connectionString);
builder.Services.AddCookieAuth();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. Configure middleware pipeline (order matters!)
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// 3. Map routes
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

Two phases: **build** (register services) and **run** (configure pipeline, start listening). We'll cover the middleware pipeline in detail in Topics 4.

See: `../Program.cs`

---

[← Previous: Introduction](./01-introduction.md) | [Back to Index](./README.md) | [Next: Project Structure →](./03-project-structure.md)

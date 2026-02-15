using eCommmerce.Auth;
using eCommmerce.BusinessLogics.EF;
using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Seeders;
using eCommmerce.Filters;
using eCommmerce.Infrastructure;
using eCommmerce.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddBusinessLogicsEF(connectionString);
builder.Services.AddCookieAuth();
builder.Services.AddAuthorizationPolicies();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CurrentUserFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

builder.Services.AddScoped<CurrentUserFilter>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowConfigured", policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var enableSwagger = builder.Configuration.GetValue<bool>("App:EnableSwagger");
if (enableSwagger)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "eCommerce API",
            Version = "v1"
        });
    });
}

var app = builder.Build();

await MigrationManager.MigrateAsync(app);

var enableSeed = app.Configuration.GetValue<bool>("App:EnableSeedData");
if (enableSeed)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DataSeeder.SeedAsync(context);
}

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "eCommerce API v1"));
}

app.UseHttpsRedirection();

var cacheMaxAge = app.Configuration.GetValue<int>("App:StaticFileCache:MaxAgeSeconds", 604800);
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = $"public, max-age={cacheMaxAge}";
    }
});

app.UseCors("AllowConfigured");
app.UseRouting();

var rateLimitEnabled = app.Configuration.GetValue<bool>("App:RateLimiting:Enabled", true);
if (rateLimitEnabled)
{
    app.UseMiddleware<RateLimitingMiddleware>();
}

app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<AuditLoggingMiddleware>();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

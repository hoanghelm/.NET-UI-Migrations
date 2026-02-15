using eCommmerce.BusinessLogics.EF.DTOs.Categories;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.Common.Constants;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace eCommmerce.BusinessLogics.EF.Services;

public class CacheManager : ICacheManager, IHostedService, IDisposable
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheManager> _logger;
    private Timer? _refreshTimer;

    public CacheManager(IServiceScopeFactory scopeFactory, IMemoryCache cache, ILogger<CacheManager> logger)
    {
        _scopeFactory = scopeFactory;
        _cache = cache;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = InitializeAsync();
        _refreshTimer = new Timer(_ => _ = RefreshAsync(), null, TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(30));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _refreshTimer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public async Task InitializeAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var categories = await unitOfWork.Categories.GetActiveAsync();
            _cache.Set(CacheKeys.Categories, categories.ToDto().ToList(), TimeSpan.FromHours(1));

            _logger.LogInformation("Cache initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize cache");
        }
    }

    public async Task RefreshAsync()
    {
        _logger.LogInformation("Refreshing cache...");
        await InitializeAsync();
    }

    public IEnumerable<CategoryDto>? GetCategories()
        => _cache.TryGetValue(CacheKeys.Categories, out List<CategoryDto>? categories) ? categories : null;

    public void InvalidateCategories()
        => _cache.Remove(CacheKeys.Categories);

    public void Dispose()
    {
        _refreshTimer?.Dispose();
    }
}

[← Previous: Topic 28](./28-static-files-optimization.md) | [Back to Index](./README.md) | [Next: Topic 30 →](./30-current-user-injection.md)

# Topics 29: Caching Strategy

Every time a user loads the product page, we need the list of categories for the sidebar filter. Categories barely change -- maybe once a week. Hitting the database every single request for data that rarely changes is wasteful. That is where caching comes in.

## IMemoryCache Basics

.NET Core provides `IMemoryCache` out of the box. The basic API is simple:

```csharp
// Store a value
_cache.Set("my-key", myData, TimeSpan.FromHours(1));

// Retrieve a value
if (_cache.TryGetValue("my-key", out MyType? data))
{
    // cache hit
}
```

You set a key, a value, and an expiration time. After that time, the entry is evicted automatically.

## Our CacheManager -- Auto-Refresh Pattern

We took this a step further. Instead of just caching on first access, our `CacheManager` pre-loads data at startup and refreshes it on a timer.

See: `../../../eCommmerce.BusinessLogics.EF/Services/CacheManager.cs`

```csharp
public class CacheManager : ICacheManager, IHostedService, IDisposable
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMemoryCache _cache;
    private Timer? _refreshTimer;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = InitializeAsync();
        _refreshTimer = new Timer(_ => _ = RefreshAsync(), null,
            TimeSpan.FromMinutes(30), TimeSpan.FromMinutes(30));
        return Task.CompletedTask;
    }

    public async Task InitializeAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var categories = await unitOfWork.Categories.GetActiveAsync();
        _cache.Set(CacheKeys.Categories, categories.ToDto().ToList(), TimeSpan.FromHours(1));
    }

    public IEnumerable<CategoryDto>? GetCategories()
        => _cache.TryGetValue(CacheKeys.Categories, out List<CategoryDto>? categories) ? categories : null;

    public void InvalidateCategories()
        => _cache.Remove(CacheKeys.Categories);
}
```

Key design decisions:
- **`IHostedService`** -- starts with the app, runs in the background
- **Timer-based refresh** -- every 30 minutes, reload from the database
- **`IServiceScopeFactory`** -- creates a new DI scope since hosted services are singletons
- **Explicit invalidation** -- when someone updates a category, call `InvalidateCategories()`

## Cache Keys

See: `../../../eCommmerce.Common/Constants/CacheKeys.cs`

```csharp
public static class CacheKeys
{
    public const string Categories = "master:categories";
    public const string Roles = "master:roles";
    public const string Permissions = "master:permissions";
    public const string RolePermissions = "master:role-permissions:{0}";

    public static string RolePermissionKey(Guid roleId) => string.Format(RolePermissions, roleId);
}
```

We use a `master:` prefix to distinguish master data cache entries from other types. The `RolePermissions` key uses a template with `{0}` so each role gets its own cache entry.

## How Services Use the Cache

The pattern is: check the cache first, fall back to the database if needed.

```csharp
public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
{
    var cached = _cacheManager.GetCategories();
    if (cached != null)
        return cached;

    // Cache miss -- load from database
    var categories = await _unitOfWork.Categories.GetActiveAsync();
    return categories.ToDto();
}
```

Most requests will hit the cache. The database is only queried when the cache is cold (app just started, or data was invalidated).

## Cache Invalidation

This is the hard part. When should you clear the cache?

- **After creating a category** -- new data needs to appear
- **After updating a category** -- changed data needs to be reflected
- **After deleting a category** -- removed data needs to disappear

In the `CategoryService`, after any mutation:

```csharp
_cacheManager.InvalidateCategories();
```

The next request will miss the cache and reload from the database. Or you can wait for the 30-minute timer to refresh automatically -- depends on how stale you are willing to tolerate.

## When to Cache

Good candidates for caching:
- **Lookup data** -- categories, roles, permissions (changes rarely)
- **Configuration** -- app settings loaded once

Bad candidates:
- **User-specific data** -- carts, orders (changes frequently, per-user)
- **Real-time data** -- stock quantities that need to be accurate

---

[← Previous: Topic 28](./28-static-files-optimization.md) | [Back to Index](./README.md) | [Next: Topic 30 →](./30-current-user-injection.md)

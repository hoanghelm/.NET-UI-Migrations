[← Previous: Topic 29](./29-caching-strategy.md) | [Back to Index](./README.md) | [Next: Topic 31 →](./31-email-notifications.md)

# Topics 30: Current User Injection

Almost every page in our app needs to know who is logged in -- the navbar shows the user's name, role-based menus appear or disappear, and the backend needs the user ID for creating orders or checking permissions. We solve this in two layers: a service for the backend, and a filter for the views.

## The Problem

Without a centralized approach, you would be writing this in every controller:

```csharp
var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
var role = User.FindFirst(ClaimTypes.Role)?.Value;
// parse, null check, repeat...
```

That gets old fast.

## ClaimsPrincipal Extensions

First, we make it easy to extract user info from the claims.

See: `../../../eCommmerce.Common/Extensions/ClaimsPrincipalExtensions.cs`

```csharp
public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }

    public static string? GetUsername(this ClaimsPrincipal principal)
        => principal.FindFirst(ClaimTypes.Name)?.Value;

    public static string? GetRole(this ClaimsPrincipal principal)
        => principal.FindFirst(ClaimTypes.Role)?.Value;

    public static bool HasPermission(this ClaimsPrincipal principal, string permissionCode)
        => principal.HasClaim(AppConstants.PermissionClaimType, permissionCode);
}
```

Now instead of `User.FindFirst(ClaimTypes.NameIdentifier)?.Value` and parsing, you just call `User.GetUserId()`.

## ICurrentUserService -- For the Backend

See: `../../../eCommmerce.BusinessLogics.EF/Interfaces/ICurrentUserService.cs`

```csharp
public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Username { get; }
    string? Email { get; }
    string? FullName { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
    bool HasPermission(string permissionCode);
}
```

The implementation reads from `HttpContext.User` using those same extensions:

See: `../../../eCommmerce.BusinessLogics.EF/Services/CurrentUserService.cs`

```csharp
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public Guid? UserId => User?.GetUserId();
    public string? Role => User?.GetRole();
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
    public bool HasPermission(string permissionCode)
        => User?.HasPermission(permissionCode) ?? false;
}
```

Any service in the business layer can inject `ICurrentUserService` and get the current user's info without depending on `HttpContext` directly.

## CurrentUserFilter -- For the Views

API controllers do not need `ViewBag`, but MVC controllers do. The `CurrentUserFilter` runs before every action and populates `ViewBag.CurrentUser`.

See: `../Filters/CurrentUserFilter.cs`

```csharp
public class CurrentUserFilter : IAsyncActionFilter
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAuthService _authService;

    public CurrentUserFilter(ICurrentUserService currentUser, IAuthService authService)
    {
        _currentUser = currentUser;
        _authService = authService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            var result = await _authService.GetCurrentUserAsync(_currentUser.UserId.Value);
            if (result.IsSuccess && context.Controller is Controller controller)
            {
                controller.ViewBag.CurrentUser = result.Data;
            }
        }
        await next();
    }
}
```

It checks if the user is authenticated, loads their full profile from the database, and puts it in `ViewBag`. The layout uses it directly:

```html
@{
    var currentUser = ViewBag.CurrentUser as CurrentUserDto;
}
@if (currentUser != null && currentUser.IsAuthenticated)
{
    <span>@currentUser.FullName</span>
}
```

## Global Registration

The filter is registered globally in `Program.cs`:

```csharp
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CurrentUserFilter>();
});
builder.Services.AddScoped<CurrentUserFilter>();
```

Every request to every controller runs through this filter. No controller needs to manually load user data.

## The Full Flow

1. User sends a request with an auth cookie
2. Authentication middleware decodes the cookie into `ClaimsPrincipal`
3. `CurrentUserService` reads claims via extension methods
4. `CurrentUserFilter` loads full user data into `ViewBag`
5. Views render the user's name, role, and menus
6. Backend services access `ICurrentUserService` for business logic

---

[← Previous: Topic 29](./29-caching-strategy.md) | [Back to Index](./README.md) | [Next: Topic 31 →](./31-email-notifications.md)

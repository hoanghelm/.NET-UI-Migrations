# Topics 17: Authentication with Cookies

[Back to Index](./README.md) | [Next: Authorization: Roles & Policies ->](./18-authorization-roles-policies.md)

---

## How Cookie Authentication Works

Cookie auth is the simplest authentication model for web apps. Here's the flow:

1. User submits login form (username + password)
2. Server validates credentials
3. Server creates an encrypted cookie containing user info (claims)
4. Browser stores the cookie and sends it with every subsequent request
5. Server decrypts the cookie on each request to know who you are

No tokens, no bearer headers -- the browser handles everything automatically.

## Configuring Cookie Auth in .NET Core

See: `../Auth/CookieAuthenticationSetup.cs`

```csharp
public static IServiceCollection AddCookieAuth(this IServiceCollection services)
{
    services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/storefront/auth/login";
            options.AccessDeniedPath = "/storefront/auth/access-denied";
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.Cookie.Name = "eCommerce.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
        });

    return services;
}
```

This is registered in `Program.cs` with one line:

```csharp
builder.Services.AddCookieAuth();
```

### Why Each Setting Matters

| Setting | Value | Why |
|---------|-------|-----|
| `HttpOnly = true` | Browser JS cannot read the cookie | Prevents XSS attacks from stealing session data |
| `SameSite = Lax` | Cookie sent on top-level navigations only | Protects against CSRF while allowing normal links to work |
| `SlidingExpiration = true` | Timer resets on each request | Active users stay logged in; idle users get logged out |
| `ExpireTimeSpan = 8 hours` | Cookie dies after 8 hours of inactivity | Balances convenience with security |
| `LoginPath` | Where unauthenticated users get redirected | .NET auto-redirects 401s here for MVC requests |

## Claims -- Carrying User Info in the Cookie

Claims are key-value pairs baked into the authentication cookie. Think of them as the user's ID badge -- every request carries this info without hitting the database.

See: `../Areas/Storefront/Controllers/AuthController.cs` -- the `SignInUser` method

```csharp
private async Task SignInUser(UserDto user)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Role, user.RoleName ?? string.Empty),
        new(AppConstants.FullNameClaimType, user.FullName)
    };

    // Each permission becomes its own claim
    if (user.Permissions != null)
    {
        foreach (var perm in user.Permissions)
            claims.Add(new Claim(AppConstants.PermissionClaimType, perm));
    }

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity),
        new AuthenticationProperties { IsPersistent = true });
}
```

The claim types used come from `AppConstants`:

```csharp
public const string PermissionClaimType = "Permission";
public const string FullNameClaimType = "FullName";
```

See: `../../eCommmerce.Common/Constants/AppConstants.cs`

## The Login Flow

See: `../Areas/Storefront/Controllers/AuthController.cs`

```csharp
[HttpPost]
public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
{
    if (!ModelState.IsValid) return View(dto);

    var result = await _authService.LoginAsync(dto);
    if (!result.IsSuccess || !result.Data!.IsSuccess)
    {
        ModelState.AddModelError("", result.Data?.ErrorMessage ?? "Login failed.");
        return View(dto);
    }

    await SignInUser(result.Data.UserDto!);

    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        return LocalRedirect(returnUrl);

    return RedirectByRole(result.Data.UserDto!.RoleName);
}
```

The flow is: validate model -> call auth service -> create claims -> sign in -> redirect. Notice `Url.IsLocalUrl(returnUrl)` -- this prevents open redirect attacks where someone could craft a URL that redirects users to a malicious site after login.

## Sign-Out

Sign-out is one line -- it clears the cookie:

```csharp
[HttpGet]
public async Task<IActionResult> Logout()
{
    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return RedirectToAction("Login");
}
```

## Role-Based Redirect After Login

After login, users go to different dashboards based on their role:

```csharp
private IActionResult RedirectByRole(string? role)
{
    return role switch
    {
        "Admin" or "Manager" or "Warehouse" => RedirectToAction("Index", "Dashboard", new { area = "Backoffice" }),
        _ => RedirectToAction("Index", "Home", new { area = "Storefront" })
    };
}
```

## Key Takeaways

- Cookie auth is handled entirely by the framework once configured
- Claims travel with every request -- no extra DB lookups needed for basic user info
- `HttpOnly` and `SameSite` are your first line of defense against XSS and CSRF
- Always validate `returnUrl` with `Url.IsLocalUrl()` to prevent open redirects

---

[Back to Index](./README.md) | [Next: Authorization: Roles & Policies ->](./18-authorization-roles-policies.md)

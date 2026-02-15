# Topics 20: API Key Authentication

[<- Previous: CORS Security](./19-cors-security.md) | [Back to Index](./README.md) | [Next: Middleware Fundamentals ->](./21-middleware-fundamentals.md)

---

## Why API Keys?

Cookie auth works great for users browsing your site. But what about:

- External systems calling your API (webhooks, integrations)
- Automated scripts or cron jobs
- Third-party partners that need access to specific endpoints

These don't have a browser session. Instead, they pass an API key in the request header.

## How Our API Key Middleware Works

See: `../Middleware/ApiKeyAuthenticationMiddleware.cs`

```csharp
public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only apply to /api/public/* routes
        if (!context.Request.Path.StartsWithSegments("/api/public"))
        {
            await _next(context);
            return;
        }

        // Check for the X-Api-Key header
        if (!context.Request.Headers.TryGetValue(
            AppConstants.ApiKeyHeaderName, out var apiKey) || string.IsNullOrWhiteSpace(apiKey))
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            var response = ApiResponse<object>.Fail("API key is required.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            return;
        }

        // Validate against database
        var apiKeyService = context.RequestServices.GetRequiredService<IApiKeyService>();
        var result = await apiKeyService.ValidateAsync(apiKey!);

        if (!result.IsSuccess)
        {
            context.Response.StatusCode = 401;
            // ... return error
            return;
        }

        await _next(context);
    }
}
```

The header name is defined in `AppConstants`:

```csharp
public const string ApiKeyHeaderName = "X-Api-Key";
```

See: `../../eCommmerce.Common/Constants/AppConstants.cs`

### The Logic Step by Step

1. **Path check**: If the request isn't going to `/api/public/*`, skip entirely and pass to the next middleware
2. **Header check**: Look for `X-Api-Key` header. Missing? Return 401.
3. **Validation**: Call `IApiKeyService.ValidateAsync()` to check the key against the database. Invalid or revoked? Return 401.
4. **Pass through**: Key is valid -- let the request continue down the pipeline.

## The IApiKeyService

See: `../../eCommmerce.BusinessLogics.EF/Interfaces/IApiKeyService.cs`

```csharp
public interface IApiKeyService
{
    Task<ServiceResult<ApiKeyDto>> CreateAsync(Guid userId, CreateApiKeyDto dto);
    Task<ServiceResult<Guid>> ValidateAsync(string key);
    Task<ServiceResult<IEnumerable<ApiKeyDto>>> GetByUserIdAsync(Guid userId);
    Task<ServiceResult> RevokeAsync(Guid id);
}
```

Keys can be created, validated, listed, and revoked. The `ValidateAsync` method returns the user ID associated with the key if it's valid.

## An Endpoint Protected by API Key

See: `../Controllers/Api/PublicOrdersController.cs`

```csharp
[Route("api/public/orders")]
public class PublicOrdersController : BaseApiController
{
    private readonly IOrderService _orderService;

    public PublicOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => ToResponse(await _orderService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => ToResponse(await _orderService.GetByIdAsync(id));
}
```

Notice there's no `[Authorize]` attribute here. The controller doesn't need one because the middleware already handles authentication for any route starting with `/api/public`. The controller just focuses on business logic.

## Registration in the Pipeline

See: `../Program.cs`

```csharp
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
```

The API key middleware runs *before* the standard authentication middleware. This way, public API routes are authenticated by the key, while everything else goes through normal cookie auth.

## Calling It

```bash
curl -H "X-Api-Key: your-key-here" https://localhost:7292/api/public/orders
```

## Key Takeaways

- API keys are for machine-to-machine communication, not for user sessions
- Use middleware to intercept requests early, before they reach controllers
- Scope the middleware to specific path prefixes (like `/api/public`) so it doesn't interfere with other auth
- Always support key revocation -- if a key leaks, you need to kill it immediately

---

[<- Previous: CORS Security](./19-cors-security.md) | [Back to Index](./README.md) | [Next: Middleware Fundamentals ->](./21-middleware-fundamentals.md)

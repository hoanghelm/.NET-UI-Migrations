# Topics 4: The Request Pipeline

[← Previous: Project Structure](./03-project-structure.md) | [Back to Index](./README.md) | [Next: Controllers & Routing →](./05-controllers-routing.md)

---

This is probably the most important topic to understand. Every HTTP request flows through a pipeline of middleware before it reaches your controller. If you don't understand this, debugging will be painful.

## The Full Picture

```
Browser sends GET /storefront/product/details/abc123
        │
        ▼
┌─────────────────────────────────┐
│        Kestrel Web Server        │
└───────────────┬─────────────────┘
                ▼
┌─────────────────────────────────┐
│  GlobalExceptionHandlerMiddleware│  ← Catches all unhandled exceptions
│  ┌─────────────────────────────┐│
│  │    HttpsRedirection         ││  ← Redirects HTTP → HTTPS
│  │  ┌─────────────────────────┐││
│  │  │    StaticFiles          │││  ← Serves css/js/images (short-circuits if matched)
│  │  │  ┌─────────────────────┐│││
│  │  │  │    CORS             ││││
│  │  │  │  ┌─────────────────┐│││││
│  │  │  │  │   Routing       ││││││
│  │  │  │  │ ┌──────────────┐│││││
│  │  │  │  │ │ RateLimiting ││││││  ← Returns 429 if too many requests
│  │  │  │  │ │┌────────────┐││││││
│  │  │  │  │ ││ ApiKeyAuth │││││││  ← Validates API key for /api/public
│  │  │  │  │ ││┌──────────┐│││││││
│  │  │  │  │ │││ AuthN    ││││││││  ← Who are you?
│  │  │  │  │ │││┌────────┐│││││││
│  │  │  │  │ ││││ AuthZ  ││││││││  ← Are you allowed?
│  │  │  │  │ ││││┌──────┐│││││││
│  │  │  │  │ │││││Audit ││││││││  ← Logs the request
│  │  │  │  │ │││││┌────┐│││││││
│  │  │  │  │ ││││││ MVC│││││││││  ← Controller action executes
│  │  │  │  │ │││││└────┘│││││││
│  │  │  │  │ ││││└──────┘│││││││
│  │  │  │  ...
└─────────────────────────────────┘
        │
        ▼
    Response flows back UP through each layer
```

This is the **onion model** -- each middleware wraps around the next. The request goes in, the response comes back out through the same layers in reverse.

## The Actual Middleware Order (from Program.cs)

Here's exactly what our project registers, in order:

```csharp
// 1. Exception handler -- MUST be first (wraps everything)
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// 2. Swagger (dev only)
app.UseSwagger();
app.UseSwaggerUI();

// 3. HTTPS redirect
app.UseHttpsRedirection();

// 4. Static files (css, js, images)
app.UseStaticFiles(new StaticFileOptions { ... });

// 5. CORS
app.UseCors("AllowConfigured");

// 6. Routing (matches URL to endpoint)
app.UseRouting();

// 7. Rate limiting (custom middleware)
app.UseMiddleware<RateLimitingMiddleware>();

// 8. API key auth (custom, for /api/public routes)
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

// 9. Authentication (cookie-based)
app.UseAuthentication();

// 10. Authorization (role/policy checks)
app.UseAuthorization();

// 11. Audit logging (logs every non-static request)
app.UseMiddleware<AuditLoggingMiddleware>();
```

See: `../Program.cs`

## Short-Circuiting

Not every request reaches the controller. Middleware can **short-circuit** the pipeline -- meaning it returns a response early and the remaining middleware never executes.

**Example: Rate Limiter** -- If a client sends too many requests, the `RateLimitingMiddleware` returns 429 immediately:

```csharp
if (entry.Requests.Count >= MaxRequests)
{
    context.Response.StatusCode = 429;
    // Write response and RETURN -- never calls _next(context)
    return;
}
await _next(context);  // Only reached if under the limit
```

See: `../Middleware/RateLimitingMiddleware.cs`

**Example: Static Files** -- If the URL matches a file in `wwwroot/`, the static files middleware serves it directly. No routing, no controller, no auth check needed.

## Why Order Matters

Think about it:
- **Exception handler first** -- if any middleware throws, we need to catch it
- **Static files before auth** -- no point authenticating a CSS file request
- **Routing before auth** -- we need to know which endpoint to check permissions for
- **Auth before audit** -- we need to know WHO made the request before logging it

Swap the order and things break silently. For example, put authentication before routing and the auth middleware won't know which endpoint requires what policy.

## The Middleware Pattern

Every custom middleware follows the same pattern:

```csharp
public class MyMiddleware
{
    private readonly RequestDelegate _next;

    public MyMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        // Do something BEFORE the next middleware
        await _next(context);  // Call next middleware
        // Do something AFTER (on the way back out)
    }
}
```

See: `../Middleware/GlobalExceptionHandlerMiddleware.cs`, `../Middleware/AuditLoggingMiddleware.cs`

---

[← Previous: Project Structure](./03-project-structure.md) | [Back to Index](./README.md) | [Next: Controllers & Routing →](./05-controllers-routing.md)

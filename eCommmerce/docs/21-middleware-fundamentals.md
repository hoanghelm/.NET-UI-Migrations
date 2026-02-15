# Topics 21: Middleware Fundamentals

[<- Previous: API Key Authentication](./20-api-key-authentication.md) | [Back to Index](./README.md) | [Next: Rate Limiting ->](./22-rate-limiting.md)

---

## What Is Middleware?

Middleware is code that runs on every HTTP request, forming a pipeline. Each piece of middleware can:

- Do something with the request **before** passing it down
- Call the next middleware in the chain
- Do something with the response **after** it comes back

Think of it like layers of an onion -- the request enters from the outside, passes through each layer, hits the controller, then the response travels back out through the same layers in reverse.

## The Onion Model

```
Request  -->  [Exception Handler]  -->  [CORS]  -->  [Rate Limiting]  -->  [Auth]  -->  [Controller]
Response <--  [Exception Handler]  <--  [CORS]  <--  [Rate Limiting]  <--  [Auth]  <--  [Controller]
```

Each middleware wraps the ones inside it. The outermost middleware sees the final response, which is why the exception handler is registered first -- it catches errors from everything inside.

## The Middleware Pattern

Every custom middleware follows the same structure:

1. Constructor takes `RequestDelegate next` (the next middleware in the chain)
2. An `InvokeAsync(HttpContext context)` method does the work
3. Call `await _next(context)` to pass the request along

Here's the simplest real middleware in our project:

See: `../Middleware/AuditLoggingMiddleware.cs`

```csharp
public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkip(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        await _next(context);  // Let the request go through
        sw.Stop();

        // After the response, log what happened
        var auditService = context.RequestServices.GetRequiredService<IAuditService>();
        await auditService.LogRequestAsync(
            context.Connection.RemoteIpAddress?.ToString(),
            /* ... */
            context.Response.StatusCode,
            sw.ElapsedMilliseconds);
    }
}
```

Notice the pattern: start timer *before* `_next()`, stop timer *after*. The middleware wraps around the rest of the pipeline.

## Registering Middleware

See: `../Program.cs`

```csharp
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
// ... built-in middleware ...
app.UseMiddleware<RateLimitingMiddleware>();
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AuditLoggingMiddleware>();
```

`app.UseMiddleware<T>()` is how you plug in a custom middleware class.

## Short-Circuiting

Middleware can stop the request from going further by simply **not calling** `_next(context)`. Our API key middleware does this:

See: `../Middleware/ApiKeyAuthenticationMiddleware.cs`

```csharp
if (!context.Request.Headers.TryGetValue(AppConstants.ApiKeyHeaderName, out var apiKey))
{
    context.Response.StatusCode = 401;
    await context.Response.WriteAsync(/* error JSON */);
    return;  // No _next() call -- pipeline stops here
}
```

When the API key is missing, the middleware writes a 401 response and returns. The request never reaches the controller.

## Order Matters

Look at our pipeline order in `Program.cs`:

```csharp
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();  // 1. Catch all errors
app.UseHttpsRedirection();                               // 2. Force HTTPS
app.UseStaticFiles(...);                                  // 3. Serve CSS/JS/images
app.UseCors("AllowConfigured");                           // 4. CORS headers
app.UseRouting();                                         // 5. Route matching
app.UseMiddleware<RateLimitingMiddleware>();               // 6. Rate limit
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();       // 7. API key check
app.UseAuthentication();                                  // 8. Cookie auth
app.UseAuthorization();                                   // 9. Policy check
app.UseMiddleware<AuditLoggingMiddleware>();               // 10. Log request
```

Why this order?

- **Exception handler first**: It wraps everything, so any error anywhere gets caught
- **Static files before auth**: No need to authenticate requests for CSS and images
- **Rate limiting before auth**: Block abusive traffic before wasting time on authentication
- **Audit logging after auth**: By this point, we know who the user is (from claims), so we can log their identity

If you moved the exception handler to the end, it would only catch errors from things registered after it -- which is nothing. Order is everything.

## Dependency Injection in Middleware

Notice that middleware constructors only take `RequestDelegate` and singleton services. For scoped services (like database-backed services), resolve them inside `InvokeAsync`:

```csharp
var auditService = context.RequestServices.GetRequiredService<IAuditService>();
```

This gets a fresh scoped instance per request, which is what you want for anything touching a database.

## Key Takeaways

- Middleware runs on every request in the order you register it
- Always take `RequestDelegate` in the constructor, call `_next(context)` to continue
- Skip `_next()` to short-circuit (return early with an error)
- Registration order defines execution order -- think carefully about what wraps what
- Use `context.RequestServices` for scoped dependencies, not constructor injection

---

[<- Previous: API Key Authentication](./20-api-key-authentication.md) | [Back to Index](./README.md) | [Next: Rate Limiting ->](./22-rate-limiting.md)

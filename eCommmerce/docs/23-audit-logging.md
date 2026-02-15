# Topics 23: Audit Logging

[<- Previous: Rate Limiting](./22-rate-limiting.md) | [Back to Index](./README.md) | [Next: Global Exception Handling ->](./24-exception-handling.md)

---

## Why Audit Logging?

When something goes wrong in production -- a user says "I didn't place that order," or you need to investigate a security incident -- you need to know who did what and when.

Audit logging captures:

- **Who**: The user ID (if authenticated)
- **What**: The HTTP method and URL path
- **When**: Timestamps and request duration
- **Where**: Client IP address and browser info
- **Result**: HTTP status code (did it succeed or fail?)

## Our Implementation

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
        await _next(context);
        sw.Stop();

        try
        {
            var auditService = context.RequestServices.GetRequiredService<IAuditService>();
            var userId = context.User?.GetUserId();
            var userAgent = context.Request.Headers.UserAgent.ToString();

            await auditService.LogRequestAsync(
                context.Connection.RemoteIpAddress?.ToString(),
                userAgent,
                userAgent,
                context.Request.Path.ToString(),
                context.Request.Method,
                userId,
                context.Response.StatusCode,
                sw.ElapsedMilliseconds);
        }
        catch { }  // Never let audit logging crash the app
    }
}
```

### Key Design Decisions

**The `Stopwatch` wraps the entire pipeline.** It starts before `_next(context)` and stops after. This gives you the total time from request received to response ready -- useful for spotting slow endpoints.

**The `try/catch` is silent.** If the audit service throws (database down, disk full), the request still succeeds. Audit logging is important, but not more important than serving the actual request.

**User ID comes from claims.** The middleware runs after authentication, so `context.User` is already populated. The `GetUserId()` extension method extracts the ID from the `NameIdentifier` claim.

## Skipping Irrelevant Requests

Not every request needs auditing. Static files and Swagger docs are noise:

```csharp
private static bool ShouldSkip(PathString path)
{
    var p = path.ToString().ToLower();
    return p.StartsWith("/css") || p.StartsWith("/js")
        || p.StartsWith("/images") || p.StartsWith("/lib")
        || p.StartsWith("/swagger") || p.Contains(".");
}
```

This filters out CSS, JavaScript, images, library files, Swagger UI, and any path with a file extension (like `.ico` or `.map`). You only want to audit actual page loads and API calls.

## The IAuditService Interface

See: `../../eCommmerce.BusinessLogics.EF/Interfaces/IAuditService.cs`

```csharp
public interface IAuditService
{
    Task LogRequestAsync(
        string? ipAddress,
        string? browser,
        string? userAgent,
        string url,
        string method,
        Guid? userId,
        int statusCode,
        long executionTimeMs);
}
```

The implementation writes to the `AuditLog` table in the database. This gives you a queryable record of every significant request.

## Pipeline Placement

See: `../Program.cs`

```csharp
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AuditLoggingMiddleware>();  // After auth
```

The audit middleware is registered **after** authentication and authorization. This is intentional -- by this point, we know who the user is (from the decoded cookie) and whether they were authorized. We can log their identity along with the request.

## What You Can Do With Audit Data

Once you have audit logs in the database, you can:

- Track user activity for compliance (GDPR, SOX)
- Identify suspicious patterns (repeated failed logins, unusual access times)
- Debug production issues ("the user hit this endpoint 3 times at 2:14 PM")
- Monitor endpoint performance (which endpoints are slowest?)
- Generate usage reports

## Key Takeaways

- Audit logging captures who did what, when, and how long it took
- Place it after authentication so you have access to user identity
- Always wrap audit code in try/catch -- never let logging break the app
- Skip static files to avoid noise in your logs
- Use `Stopwatch` to measure request duration across the full pipeline

---

[<- Previous: Rate Limiting](./22-rate-limiting.md) | [Back to Index](./README.md) | [Next: Global Exception Handling ->](./24-exception-handling.md)

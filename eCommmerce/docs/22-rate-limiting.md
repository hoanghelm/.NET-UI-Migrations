# Topics 22: Rate Limiting

[<- Previous: Middleware Fundamentals](./21-middleware-fundamentals.md) | [Back to Index](./README.md) | [Next: Audit Logging ->](./23-audit-logging.md)

---

## Why Rate Limiting?

Without rate limiting, a single client can hammer your server with thousands of requests per second. This can:

- Crash your server or database
- Run up your cloud bill
- Enable brute-force attacks on login endpoints
- Degrade performance for legitimate users

Rate limiting puts a cap on how many requests a client can make in a time window.

## Our Implementation

See: `../Middleware/RateLimitingMiddleware.cs`

```csharp
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ConcurrentDictionary<string, RateLimitEntry> _clients = new();
    private const int MaxRequests = 100;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public RateLimitingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var entry = _clients.GetOrAdd(clientIp, _ => new RateLimitEntry());

        lock (entry)
        {
            // Remove expired timestamps
            entry.Requests.RemoveAll(t => t < DateTime.UtcNow - Window);

            if (entry.Requests.Count >= MaxRequests)
            {
                context.Response.StatusCode = 429;
                context.Response.ContentType = "application/json";
                var response = ApiResponse<object>.Fail("Too many requests. Please try again later.");
                context.Response.WriteAsync(JsonSerializer.Serialize(response)).GetAwaiter().GetResult();
                return;  // Short-circuit -- don't call _next
            }

            entry.Requests.Add(DateTime.UtcNow);
        }

        await _next(context);
    }

    private class RateLimitEntry
    {
        public List<DateTime> Requests { get; } = new();
    }
}
```

### How It Works

1. **Identify the client** by IP address
2. **Look up their request history** in a `ConcurrentDictionary` (thread-safe, in-memory)
3. **Clean up old entries** -- remove timestamps older than the 1-minute window
4. **Check the count** -- if they've hit 100 requests in the last minute, return `429 Too Many Requests`
5. **Record the request** -- add current timestamp to their list
6. **Pass through** if under the limit

The `ConcurrentDictionary` is static, so it's shared across all requests and survives the middleware's per-request lifetime.

## The 429 Status Code

HTTP `429 Too Many Requests` is the standard status code for rate limiting. Clients that respect HTTP standards will back off when they see this.

## Configuration

See: `../appsettings.json`

```json
{
  "App": {
    "RateLimiting": {
      "MaxRequestsPerMinute": 100,
      "Enabled": true
    }
  }
}
```

The middleware can be toggled on/off via config. In `Program.cs`:

```csharp
var rateLimitEnabled = app.Configuration.GetValue<bool>("App:RateLimiting:Enabled", true);
if (rateLimitEnabled)
{
    app.UseMiddleware<RateLimitingMiddleware>();
}
```

See: `../Program.cs`

### Per-Environment Settings

See: `../appsettings.Development.json` -- rate limiting is **disabled** during development:

```json
{ "App": { "RateLimiting": { "Enabled": false } } }
```

See: `../appsettings.Production.json` -- stricter limit in production:

```json
{ "App": { "RateLimiting": { "MaxRequestsPerMinute": 60, "Enabled": true } } }
```

You don't want rate limiting slowing you down during development, but you definitely want it in production.

## Sliding Window Approach

This implementation uses a **sliding window** -- it tracks the exact timestamp of each request and removes ones older than 1 minute. This is more accurate than a **fixed window** (which resets at the top of every minute and can allow bursts at the boundary).

## Limitations of This Approach

This is a simple, single-server solution. For production at scale, consider:

- **No persistence**: If the app restarts, all rate limit data is lost
- **Single server only**: If you have multiple servers behind a load balancer, each tracks separately
- **Memory growth**: The `ConcurrentDictionary` grows with unique IPs and never shrinks old entries

For distributed systems, use Redis-backed rate limiting or .NET 7+'s built-in `Microsoft.AspNetCore.RateLimiting` middleware.

## Key Takeaways

- Rate limiting protects your server from abuse and brute-force attacks
- `ConcurrentDictionary` gives you thread-safe, in-memory tracking
- Always return `429` status code so clients know they're being throttled
- Make it configurable -- disable in dev, enable in production
- For multi-server deployments, use a distributed store like Redis

---

[<- Previous: Middleware Fundamentals](./21-middleware-fundamentals.md) | [Back to Index](./README.md) | [Next: Audit Logging ->](./23-audit-logging.md)

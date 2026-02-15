using eCommmerce.Common.Models;
using System.Collections.Concurrent;
using System.Text.Json;

namespace eCommmerce.Middleware;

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
            entry.Requests.RemoveAll(t => t < DateTime.UtcNow - Window);

            if (entry.Requests.Count >= MaxRequests)
            {
                context.Response.StatusCode = 429;
                context.Response.ContentType = "application/json";
                var response = ApiResponse<object>.Fail("Too many requests. Please try again later.");
                context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase })).GetAwaiter().GetResult();
                return;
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

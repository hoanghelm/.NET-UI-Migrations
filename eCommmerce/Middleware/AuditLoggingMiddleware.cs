using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Extensions;
using System.Diagnostics;

namespace eCommmerce.Middleware;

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
        catch { }
    }

    private static bool ShouldSkip(PathString path)
    {
        var p = path.ToString().ToLower();
        return p.StartsWith("/css") || p.StartsWith("/js") || p.StartsWith("/images") || p.StartsWith("/lib") || p.StartsWith("/swagger") || p.Contains(".");
    }
}

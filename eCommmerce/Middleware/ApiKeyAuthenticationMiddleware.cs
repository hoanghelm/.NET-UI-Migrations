using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using eCommmerce.Common.Models;
using System.Text.Json;

namespace eCommmerce.Middleware;

public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/public"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(AppConstants.ApiKeyHeaderName, out var apiKey) || string.IsNullOrWhiteSpace(apiKey))
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            var response = ApiResponse<object>.Fail("API key is required.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            return;
        }

        var apiKeyService = context.RequestServices.GetRequiredService<IApiKeyService>();
        var result = await apiKeyService.ValidateAsync(apiKey!);

        if (!result.IsSuccess)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            var response = ApiResponse<object>.Fail(result.Errors.FirstOrDefault() ?? "Invalid API key.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
            return;
        }

        await _next(context);
    }
}

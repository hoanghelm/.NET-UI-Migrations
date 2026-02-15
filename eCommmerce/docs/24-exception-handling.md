# Topics 24: Global Exception Handling

[<- Previous: Audit Logging](./23-audit-logging.md) | [Back to Index](./README.md)

---

## Why Handle Exceptions Globally?

Without global exception handling, an unhandled exception in any controller or service will:

- Show a stack trace to the user (security risk -- exposes internal paths, library versions, etc.)
- Return an inconsistent error format (sometimes HTML, sometimes plain text)
- Make debugging harder because errors aren't logged consistently

A global exception handler middleware catches every exception in one place, logs it, and returns a clean, consistent response.

## Our Implementation

See: `../Middleware/GlobalExceptionHandlerMiddleware.cs`

```csharp
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Application exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, 500, "An unexpected error occurred.");
        }
    }
}
```

Two catch blocks, two purposes:

- **`AppException`**: Known, expected errors (not found, forbidden, validation). Logged as `Warning` with the actual message shown to the user.
- **`Exception`**: Unknown bugs. Logged as `Error` with full stack trace, but the user gets a generic message. Never leak internal details.

## API vs MVC Responses

The handler returns different response formats depending on who's calling:

```csharp
private static async Task HandleExceptionAsync(HttpContext context, int statusCode, string message)
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        // API consumers get JSON
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var response = ApiResponse<object>.Fail(message);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
    else
    {
        // Browser users get redirected to an error page
        context.Response.Redirect(statusCode == 404 ? "/error/not-found" : "/error");
    }
}
```

API callers expect JSON. Browser users expect a friendly error page. The path prefix `/api` determines which one.

## The Custom Exception Hierarchy

See: `../../eCommmerce.Common/Exceptions/`

The base class carries an HTTP status code:

```csharp
// AppException.cs
public class AppException : Exception
{
    public int StatusCode { get; }
    public AppException(string message, int statusCode = 500) : base(message)
    {
        StatusCode = statusCode;
    }
}
```

Each specific exception sets the appropriate status code:

```csharp
// NotFoundException.cs -- returns 404
public class NotFoundException : AppException
{
    public NotFoundException(string entity, object key)
        : base($"{entity} with key '{key}' was not found.", 404) { }
}

// ForbiddenException.cs -- returns 403
public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base(message, 403) { }
}

// ValidationException.cs -- returns 400
public class ValidationException : AppException
{
    public List<string> Errors { get; }
    public ValidationException(List<string> errors)
        : base("One or more validation errors occurred.", 400)
    {
        Errors = errors;
    }
}

// BusinessRuleException.cs -- returns 422
public class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message, 422) { }
}
```

### Status Code Mapping

| Exception | HTTP Status | When To Use |
|-----------|-------------|-------------|
| `NotFoundException` | 404 | Entity doesn't exist in DB |
| `ValidationException` | 400 | Input data is invalid |
| `ForbiddenException` | 403 | User lacks permission |
| `BusinessRuleException` | 422 | Valid data but violates a business rule |
| `AppException` | 500 (default) | General application error |
| Unhandled `Exception` | 500 | Unexpected bugs |

## How Services Use These Exceptions

In your service layer, just throw the right exception. The middleware handles the rest:

```csharp
// In a service method
var product = await _repo.GetByIdAsync(id)
    ?? throw new NotFoundException("Product", id);

if (!user.HasPermission("product-edit"))
    throw new ForbiddenException();

if (product.Stock < requestedQuantity)
    throw new BusinessRuleException("Insufficient stock.");
```

No try/catch in controllers. No manual error response building. The service throws, the middleware catches, and the right HTTP status code goes back to the client.

## Pipeline Placement

See: `../Program.cs`

```csharp
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();  // FIRST in the pipeline
// ... everything else ...
```

The exception handler is the **outermost** middleware. It wraps the entire pipeline, so it catches errors from any middleware or controller inside it.

## Key Takeaways

- One place to catch all exceptions -- consistent logging and responses
- Typed exceptions map to HTTP status codes (404, 403, 400, 422)
- Never expose stack traces or internal details to users
- API paths get JSON errors; MVC paths get redirected to error pages
- Register the exception handler **first** in the pipeline so it catches everything
- Services just `throw` -- no error handling boilerplate in controllers

---

[<- Previous: Audit Logging](./23-audit-logging.md) | [Back to Index](./README.md)

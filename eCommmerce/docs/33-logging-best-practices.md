[← Previous: Topic 32](./32-configuration-management.md) | [Back to Index](./README.md)

# Topics 33: Logging Best Practices

Logging is how your application talks to you when you are not watching. Good logging tells you what happened, when, and why. Bad logging is either silent when things go wrong or so noisy that you cannot find anything useful.

## Built-in ILogger

.NET Core provides `ILogger<T>` out of the box. You inject it and use it:

```csharp
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderStatusNotificationAsync(...)
    {
        _logger.LogInformation("[Email] To: {Email}, Order #{OrderId} status: {From} -> {To}",
            recipientEmail, orderId, fromStatus, toStatus);
        return Task.CompletedTask;
    }
}
```

The `<T>` in `ILogger<T>` is the category -- it shows up in the log output so you know which class logged the message.

## Log Levels

Use the right level for the right situation:

| Level       | When to Use                                    | Example                          |
|-------------|------------------------------------------------|----------------------------------|
| Trace       | Very detailed diagnostic info                  | "Entering method X with param Y" |
| Debug       | Development-time debugging                     | "Cache hit for key: categories"  |
| Information | Normal operations worth noting                 | "Order #123 verified"            |
| Warning     | Something unexpected but not broken            | "Slow query took 3.2 seconds"   |
| Error       | Something failed but the app continues         | "Failed to send email"           |
| Critical    | The app is about to crash                      | "Database connection lost"       |

In production you typically filter out Trace and Debug. In development you want everything.

## Configuration Per Environment

See: `../appsettings.json` (base)

```json
"Logging": {
    "LogLevel": {
        "Default": "Information",
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning"
    }
}
```

See: `../appsettings.Development.json`

```json
"Logging": {
    "LogLevel": {
        "Default": "Debug",
        "Microsoft.AspNetCore": "Information",
        "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
}
```

See: `../appsettings.Production.json`

```json
"Logging": {
    "LogLevel": {
        "Default": "Warning",
        "Microsoft.AspNetCore": "Error",
        "Microsoft.EntityFrameworkCore": "Error"
    }
}
```

Notice the progression: Development is verbose (Debug level, EF SQL queries visible), Production only logs warnings and errors. You can also set levels per namespace -- `Microsoft.AspNetCore` is separate from your app code.

## Structured Logging

Do not do this:

```csharp
_logger.LogInformation("Order " + orderId + " changed status to " + status);
```

Do this instead:

```csharp
_logger.LogInformation("Order {OrderId} changed status to {Status}", orderId, status);
```

The second form uses **structured logging**. The parameters are not just string-concatenated -- they are stored as separate fields. This means log aggregation tools (Seq, Application Insights, ELK) can filter and search by `OrderId` or `Status` individually.

Our `EmailService` already follows this pattern:

```csharp
_logger.LogInformation(
    "[Email] To: {Email} ({Name}), Subject: Order #{OrderId} status changed from {From} to {To}",
    recipientEmail, recipientName, orderId, fromStatus, toStatus);
```

## What to Log

- **Errors and exceptions** -- always, with stack traces
- **State changes** -- order status transitions, user role changes
- **Security events** -- login attempts, access denied, API key usage
- **External calls** -- email sends, third-party API calls, their response times
- **Performance concerns** -- slow queries, high memory usage

## What NOT to Log

- **Passwords** -- never, not even hashed ones
- **Auth tokens** -- session IDs, JWT tokens, API keys
- **Personal data** -- be careful with GDPR; email addresses in logs may be a compliance issue
- **Full request bodies** -- may contain credit card numbers or other sensitive data

## Audit Logging as a Complement

Our project has an `AuditLoggingMiddleware` that records every API request:

See: `../Middleware/AuditLoggingMiddleware.cs`

```csharp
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

    await auditService.LogRequestAsync(
        context.Connection.RemoteIpAddress?.ToString(),
        userAgent, userAgent,
        context.Request.Path.ToString(),
        context.Request.Method,
        userId,
        context.Response.StatusCode,
        sw.ElapsedMilliseconds);
}
```

This is separate from `ILogger` -- it writes structured audit records to the database. Application logging (ILogger) and audit logging (AuditService) serve different purposes:
- **Application logs** -- debugging and monitoring
- **Audit logs** -- compliance, security review, who did what

## What's Next

You have reached the end of the course topics. Here is what you can explore next:

- **Review the full project** -- browse the source code and see how all these patterns work together
- **Try extending it** -- add a new entity, build the repository, service, controller, and views
- **Add real email** -- swap the logger-based `EmailService` for an SMTP implementation
- **Add unit tests** -- the service layer with its interfaces is designed to be testable
- **Deploy it** -- try publishing to Azure App Service or a Docker container

Head back to the [Course Index](./README.md) to revisit any topic.

---

[← Previous: Topic 32](./32-configuration-management.md) | [Back to Index](./README.md)

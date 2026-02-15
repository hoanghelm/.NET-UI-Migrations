[← Previous: Topic 30](./30-current-user-injection.md) | [Back to Index](./README.md) | [Next: Topic 32 →](./32-configuration-management.md)

# Topics 31: Email Notifications

When an order changes status (verified, approved, rejected), the customer should be notified. Our project integrates email notifications into the order workflow so that state changes automatically trigger emails.

## When Emails Are Sent

Emails are triggered during the order workflow. Each workflow step processes the order and then sends a notification:

See: `../../../eCommmerce.BusinessLogics.EF/Workflow/Steps/VerifyOrderStep.cs`

```csharp
public class VerifyOrderStep : IWorkflowStep
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public OrderStatus FromStatus => OrderStatus.Pending;
    public OrderStatus ToStatus => OrderStatus.Verified;

    public async Task<ServiceResult> ExecuteAsync(WorkflowContext context)
    {
        // ... validation and status change logic ...

        await _unitOfWork.SaveChangesAsync();

        // Send notification AFTER the database changes are saved
        await _emailService.SendOrderStatusNotificationAsync(
            context.Order.Id,
            context.Order.Requester?.Email ?? string.Empty,
            context.Order.Requester?.FullName ?? string.Empty,
            previousStatus.ToString(),
            OrderStatus.Verified.ToString(),
            context.Notes);

        return ServiceResult.Success();
    }
}
```

The key point: the email is sent **after** `SaveChangesAsync()`. If the database update fails, no email goes out. You do not want to tell a customer their order is verified when the database save actually failed.

## The Email Service Interface

See: `../../../eCommmerce.BusinessLogics.EF/Interfaces/IEmailService.cs`

```csharp
public interface IEmailService
{
    Task SendOrderStatusNotificationAsync(
        Guid orderId, string recipientEmail, string recipientName,
        string fromStatus, string toStatus, string? notes);
}
```

Simple interface. The workflow step does not care how the email is actually sent -- SMTP, a third-party service, or just a log message.

## The Implementation

See: `../../../eCommmerce.BusinessLogics.EF/Services/EmailService.cs`

```csharp
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderStatusNotificationAsync(
        Guid orderId, string recipientEmail, string recipientName,
        string fromStatus, string toStatus, string? notes)
    {
        _logger.LogInformation(
            "[Email] To: {Email} ({Name}), Subject: Order #{OrderId} status changed from {From} to {To}. Notes: {Notes}",
            recipientEmail, recipientName, orderId, fromStatus, toStatus, notes ?? "N/A");
        return Task.CompletedTask;
    }
}
```

Right now, the implementation just logs the email. This is intentional for a demo project -- you can see exactly what would be sent without needing an SMTP server. In production, you would swap this with real SMTP or a service like SendGrid.

## Email Configuration

See: `../appsettings.json`

```json
"Email": {
    "Provider": "Logger",
    "From": "noreply@ecommerce-demo.com",
    "SmtpHost": "",
    "SmtpPort": 587,
    "SmtpUser": "",
    "SmtpPassword": ""
}
```

The production config switches to SMTP:

```json
"Email": {
    "Provider": "Smtp",
    "SmtpHost": "smtp.example.com",
    "SmtpPort": 587,
    "SmtpUser": "user@example.com",
    "SmtpPassword": "smtp_password_here"
}
```

The `Provider` field could be used to register different implementations at startup -- `Logger` for development, `Smtp` for production.

## The Integration Pattern

The workflow triggers emails, not the controller. This is important:

```
Controller -> OrderWorkflowService -> VerifyOrderStep -> EmailService
```

The controller just calls `VerifyAsync(orderId, userId, notes)`. It does not know or care about emails. The workflow step handles all the side effects: update the database, record the history, send the notification.

This means if you add a new notification channel (SMS, push notification), you only change the workflow step. No controller changes needed.

## Why Not Send Emails from the Controller?

If you put email logic in the controller, every place that triggers a status change needs to remember to send the email. With the workflow pattern, the email is part of the state transition itself. It cannot be forgotten.

---

[← Previous: Topic 30](./30-current-user-injection.md) | [Back to Index](./README.md) | [Next: Topic 32 →](./32-configuration-management.md)

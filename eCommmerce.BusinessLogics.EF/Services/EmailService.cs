using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.Extensions.Logging;

namespace eCommmerce.BusinessLogics.EF.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendOrderStatusNotificationAsync(Guid orderId, string recipientEmail, string recipientName, string fromStatus, string toStatus, string? notes)
    {
        _logger.LogInformation("[Email] To: {Email} ({Name}), Subject: Order #{OrderId} status changed from {From} to {To}. Notes: {Notes}",
            recipientEmail, recipientName, orderId, fromStatus, toStatus, notes ?? "N/A");
        return Task.CompletedTask;
    }
}

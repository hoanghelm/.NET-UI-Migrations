namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IEmailService
{
    Task SendOrderStatusNotificationAsync(Guid orderId, string recipientEmail, string recipientName, string fromStatus, string toStatus, string? notes);
}

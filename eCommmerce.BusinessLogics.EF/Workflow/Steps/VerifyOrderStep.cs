using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Workflow.Steps;

public class VerifyOrderStep : IWorkflowStep
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public VerifyOrderStep(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public OrderStatus FromStatus => OrderStatus.Pending;
    public OrderStatus ToStatus => OrderStatus.Verified;

    public async Task<ServiceResult> ExecuteAsync(WorkflowContext context)
    {
        foreach (var item in context.Order.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null)
                return ServiceResult.Failure($"Product not found for order item.");
            if (product.StockQuantity < item.Quantity)
                return ServiceResult.Failure($"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {item.Quantity}");
        }

        var previousStatus = context.Order.Status;
        context.Order.Status = OrderStatus.Verified;
        context.Order.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.OrderStatusHistory.AddAsync(new OrderStatusHistory
        {
            PurchaseRequestId = context.Order.Id,
            FromStatus = previousStatus,
            ToStatus = OrderStatus.Verified,
            ChangedByUserId = context.UserId,
            Notes = context.Notes
        });

        await _unitOfWork.SaveChangesAsync();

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

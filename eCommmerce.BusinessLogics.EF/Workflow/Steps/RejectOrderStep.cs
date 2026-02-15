using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Workflow.Steps;

public class RejectOrderStep : IWorkflowStep
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public RejectOrderStep(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public OrderStatus FromStatus => OrderStatus.Pending;
    public OrderStatus ToStatus => OrderStatus.Rejected;

    public async Task<ServiceResult> ExecuteAsync(WorkflowContext context)
    {
        var previousStatus = context.Order.Status;
        context.Order.Status = OrderStatus.Rejected;
        context.Order.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.OrderStatusHistory.AddAsync(new OrderStatusHistory
        {
            PurchaseRequestId = context.Order.Id,
            FromStatus = previousStatus,
            ToStatus = OrderStatus.Rejected,
            ChangedByUserId = context.UserId,
            Notes = context.Notes
        });

        await _unitOfWork.SaveChangesAsync();

        await _emailService.SendOrderStatusNotificationAsync(
            context.Order.Id,
            context.Order.Requester?.Email ?? string.Empty,
            context.Order.Requester?.FullName ?? string.Empty,
            previousStatus.ToString(),
            OrderStatus.Rejected.ToString(),
            context.Notes);

        return ServiceResult.Success();
    }
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Workflow;
using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Services;

public class OrderWorkflowService : IOrderWorkflowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IWorkflowStep> _steps;

    public OrderWorkflowService(IUnitOfWork unitOfWork, IEnumerable<IWorkflowStep> steps)
    {
        _unitOfWork = unitOfWork;
        _steps = steps;
    }

    public Task<ServiceResult> VerifyAsync(Guid orderId, Guid userId, string? notes)
        => ProcessAsync(orderId, userId, OrderStatus.Verified, notes);

    public Task<ServiceResult> ApproveAsync(Guid orderId, Guid userId, string? notes)
        => ProcessAsync(orderId, userId, OrderStatus.Approved, notes);

    public Task<ServiceResult> RejectAsync(Guid orderId, Guid userId, string? notes)
        => ProcessAsync(orderId, userId, OrderStatus.Rejected, notes);

    private async Task<ServiceResult> ProcessAsync(Guid orderId, Guid userId, OrderStatus targetStatus, string? notes)
    {
        var order = await _unitOfWork.PurchaseRequests.GetWithDetailsAsync(orderId);
        if (order == null)
            return ServiceResult.Failure("Order not found.");

        if (!OrderStatusTransitionMap.IsValidTransition(order.Status, targetStatus))
            return ServiceResult.Failure($"Cannot transition from {order.Status} to {targetStatus}.");

        var step = _steps.FirstOrDefault(s =>
            (s.FromStatus == order.Status && s.ToStatus == targetStatus) ||
            (s.ToStatus == targetStatus && targetStatus == OrderStatus.Rejected));

        if (step == null)
            return ServiceResult.Failure("No workflow step found for this transition.");

        var context = new WorkflowContext
        {
            Order = order,
            UserId = userId,
            Notes = notes
        };

        return await step.ExecuteAsync(context);
    }
}

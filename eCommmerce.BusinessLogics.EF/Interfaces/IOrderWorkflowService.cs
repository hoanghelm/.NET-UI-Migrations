using eCommmerce.BusinessLogics.EF.Common;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IOrderWorkflowService
{
    Task<ServiceResult> VerifyAsync(Guid orderId, Guid userId, string? notes);
    Task<ServiceResult> ApproveAsync(Guid orderId, Guid userId, string? notes);
    Task<ServiceResult> RejectAsync(Guid orderId, Guid userId, string? notes);
}

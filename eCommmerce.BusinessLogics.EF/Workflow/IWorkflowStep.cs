using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.Common.Enums;

namespace eCommmerce.BusinessLogics.EF.Workflow;

public interface IWorkflowStep
{
    OrderStatus FromStatus { get; }
    OrderStatus ToStatus { get; }
    Task<ServiceResult> ExecuteAsync(WorkflowContext context);
}

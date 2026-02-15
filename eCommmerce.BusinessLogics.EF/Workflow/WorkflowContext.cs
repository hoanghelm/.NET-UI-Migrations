using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Workflow;

public class WorkflowContext
{
    public PurchaseRequest Order { get; set; } = null!;
    public Guid UserId { get; set; }
    public string? Notes { get; set; }
}

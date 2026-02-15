using eCommmerce.Common.Enums;

namespace eCommmerce.DataAccess.EF.Entities;

public class OrderStatusHistory : BaseEntity
{
    public Guid PurchaseRequestId { get; set; }
    public OrderStatus FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }
    public Guid ChangedByUserId { get; set; }
    public string? Notes { get; set; }

    public PurchaseRequest PurchaseRequest { get; set; } = null!;
    public User ChangedByUser { get; set; } = null!;
}

using eCommmerce.Common.Enums;

namespace eCommmerce.DataAccess.EF.Entities;

public class PurchaseRequest : BaseEntity
{
    public Guid RequesterId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }

    public User Requester { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
}

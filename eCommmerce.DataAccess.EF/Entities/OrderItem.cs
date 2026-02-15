namespace eCommmerce.DataAccess.EF.Entities;

public class OrderItem : BaseEntity
{
    public Guid PurchaseRequestId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public PurchaseRequest PurchaseRequest { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

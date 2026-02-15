namespace eCommmerce.BusinessLogics.EF.DTOs.Orders;

public class PurchaseRequestListDto
{
    public Guid Id { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

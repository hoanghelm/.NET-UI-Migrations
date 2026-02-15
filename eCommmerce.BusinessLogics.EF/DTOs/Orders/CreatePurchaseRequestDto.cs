using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.Orders;

public class CreatePurchaseRequestDto
{
    [StringLength(500)]
    public string? Notes { get; set; }
}

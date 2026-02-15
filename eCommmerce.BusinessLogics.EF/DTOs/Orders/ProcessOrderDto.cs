using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.Orders;

public class ProcessOrderDto
{
    [Required]
    public Guid OrderId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}

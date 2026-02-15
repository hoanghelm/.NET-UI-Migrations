using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.Cart;

public class UpdateCartItemDto
{
    [Required]
    public Guid CartItemId { get; set; }

    [Required]
    [Range(1, 999)]
    public int Quantity { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.Cart;

public class AddToCartDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    [Range(1, 999)]
    public int Quantity { get; set; }
}

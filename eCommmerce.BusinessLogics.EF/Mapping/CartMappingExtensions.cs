using eCommmerce.BusinessLogics.EF.DTOs.Cart;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Mapping;

public static class CartMappingExtensions
{
    public static CartDto ToDto(this Cart entity) => new()
    {
        Id = entity.Id,
        UserId = entity.UserId,
        Items = entity.Items?.Select(i => i.ToDto()).ToList() ?? new List<CartItemDto>()
    };

    public static CartItemDto ToDto(this CartItem entity) => new()
    {
        Id = entity.Id,
        ProductId = entity.ProductId,
        ProductName = entity.Product?.Name ?? string.Empty,
        ProductSKU = entity.Product?.SKU ?? string.Empty,
        Quantity = entity.Quantity,
        UnitPrice = entity.Product?.Price ?? 0,
        ImageUrl = entity.Product?.ImageUrl
    };
}

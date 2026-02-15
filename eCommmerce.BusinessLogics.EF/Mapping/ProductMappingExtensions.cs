using eCommmerce.BusinessLogics.EF.DTOs.Products;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Mapping;

public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        SKU = entity.SKU,
        Price = entity.Price,
        StockQuantity = entity.StockQuantity,
        CategoryId = entity.CategoryId,
        CategoryName = entity.Category?.Name,
        ImageUrl = entity.ImageUrl,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static IEnumerable<ProductDto> ToDto(this IEnumerable<Product> entities)
        => entities.Select(e => e.ToDto());

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        SKU = dto.SKU,
        Price = dto.Price,
        StockQuantity = dto.StockQuantity,
        CategoryId = dto.CategoryId,
        ImageUrl = dto.ImageUrl,
        IsActive = dto.IsActive
    };
}

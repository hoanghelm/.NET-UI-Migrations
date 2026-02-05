using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.DataAccess.Entities;

namespace eCommmerce.BusinessLogics.Mapping;

public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product entity)
    {
        return new ProductDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            SKU = entity.SKU,
            Price = entity.Price,
            StockQuantity = entity.StockQuantity,
            Category = entity.Category,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public static IEnumerable<ProductDto> ToDto(this IEnumerable<Product> entities)
    {
        return entities.Select(e => e.ToDto());
    }

    public static Product ToEntity(this CreateProductDto dto)
    {
        return new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            SKU = dto.SKU,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Category = dto.Category,
            IsActive = dto.IsActive
        };
    }

    public static Product ToEntity(this UpdateProductDto dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            SKU = dto.SKU,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Category = dto.Category,
            IsActive = dto.IsActive
        };
    }
}

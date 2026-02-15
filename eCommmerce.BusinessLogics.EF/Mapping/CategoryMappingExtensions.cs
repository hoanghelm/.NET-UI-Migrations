using eCommmerce.BusinessLogics.EF.DTOs.Categories;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Mapping;

public static class CategoryMappingExtensions
{
    public static CategoryDto ToDto(this Category entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        IsActive = entity.IsActive,
        SortOrder = entity.SortOrder,
        ProductCount = entity.Products?.Count ?? 0
    };

    public static IEnumerable<CategoryDto> ToDto(this IEnumerable<Category> entities)
        => entities.Select(e => e.ToDto());

    public static Category ToEntity(this CreateCategoryDto dto) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        IsActive = dto.IsActive,
        SortOrder = dto.SortOrder
    };
}

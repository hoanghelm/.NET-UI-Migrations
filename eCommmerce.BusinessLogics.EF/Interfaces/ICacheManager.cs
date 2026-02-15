using eCommmerce.BusinessLogics.EF.DTOs.Categories;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface ICacheManager
{
    Task InitializeAsync();
    Task RefreshAsync();
    IEnumerable<CategoryDto>? GetCategories();
    void InvalidateCategories();
}

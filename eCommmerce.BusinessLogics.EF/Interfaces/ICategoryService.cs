using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Categories;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface ICategoryService
{
    Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllAsync();
    Task<ServiceResult<IEnumerable<CategoryDto>>> GetActiveAsync();
    Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto);
    Task<ServiceResult<CategoryDto>> UpdateAsync(UpdateCategoryDto dto);
    Task<ServiceResult> DeleteAsync(Guid id);
}

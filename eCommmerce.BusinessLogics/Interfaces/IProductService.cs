using eCommmerce.BusinessLogics.Common;
using eCommmerce.BusinessLogics.DTOs;

namespace eCommmerce.BusinessLogics.Interfaces;

public interface IProductService
{
    Task<ServiceResult<PagedResultDto<ProductDto>>> GetAllAsync(ProductFilterDto filter);
    Task<ServiceResult<ProductDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ServiceResult<ProductDto>> UpdateAsync(UpdateProductDto dto);
    Task<ServiceResult> DeleteAsync(Guid id);
    Task<ServiceResult<IEnumerable<string>>> GetCategoriesAsync();
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Products;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IProductService
{
    Task<ServiceResult<PagedResultDto<ProductDto>>> GetAllAsync(ProductFilterDto filter);
    Task<ServiceResult<ProductDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ServiceResult<ProductDto>> UpdateAsync(UpdateProductDto dto);
    Task<ServiceResult> DeleteAsync(Guid id);
}

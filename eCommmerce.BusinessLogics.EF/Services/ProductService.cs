using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Products;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.BusinessLogics.EF.Validators;
using eCommmerce.Common.Extensions;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.BusinessLogics.EF.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(IUnitOfWork unitOfWork, IValidator<CreateProductDto> createValidator, IValidator<UpdateProductDto> updateValidator)
    {
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<ServiceResult<PagedResultDto<ProductDto>>> GetAllAsync(ProductFilterDto filter)
    {
        var query = _unitOfWork.Products.Query()
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) || p.SKU.ToLower().Contains(term) || (p.Description != null && p.Description.ToLower().Contains(term)));
        }

        query = query
            .WhereIf(filter.CategoryId.HasValue, p => p.CategoryId == filter.CategoryId)
            .WhereIf(filter.MinPrice.HasValue, p => p.Price >= filter.MinPrice!.Value)
            .WhereIf(filter.MaxPrice.HasValue, p => p.Price <= filter.MaxPrice!.Value)
            .WhereIf(filter.IsActive.HasValue, p => p.IsActive == filter.IsActive!.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "sku" => filter.SortDescending ? query.OrderByDescending(p => p.SKU) : query.OrderBy(p => p.SKU),
            "createdat" => filter.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
            "stockquantity" => filter.SortDescending ? query.OrderByDescending(p => p.StockQuantity) : query.OrderBy(p => p.StockQuantity),
            _ => filter.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name)
        };

        var totalCount = await query.CountAsync();
        var items = await query.PageBy(filter.PageNumber, filter.PageSize).ToListAsync();

        return ServiceResult<PagedResultDto<ProductDto>>.Success(new PagedResultDto<ProductDto>
        {
            Items = items.ToDto().ToList(),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    public async Task<ServiceResult<ProductDto>> GetByIdAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetWithCategoryAsync(id);
        if (product == null)
            return ServiceResult<ProductDto>.Failure("Product not found.");
        return ServiceResult<ProductDto>.Success(product.ToDto());
    }

    public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var validation = _createValidator.Validate(dto);
        if (!validation.IsSuccess) return ServiceResult<ProductDto>.Failure(validation.Errors);

        var existing = await _unitOfWork.Products.GetBySKUAsync(dto.SKU);
        if (existing != null)
            return ServiceResult<ProductDto>.Failure("A product with this SKU already exists.");

        var entity = dto.ToEntity();
        await _unitOfWork.Products.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Products.GetWithCategoryAsync(entity.Id);
        return ServiceResult<ProductDto>.Success(created!.ToDto());
    }

    public async Task<ServiceResult<ProductDto>> UpdateAsync(UpdateProductDto dto)
    {
        var validation = _updateValidator.Validate(dto);
        if (!validation.IsSuccess) return ServiceResult<ProductDto>.Failure(validation.Errors);

        var entity = await _unitOfWork.Products.GetByIdAsync(dto.Id);
        if (entity == null) return ServiceResult<ProductDto>.Failure("Product not found.");

        var skuConflict = await _unitOfWork.Products.GetBySKUAsync(dto.SKU);
        if (skuConflict != null && skuConflict.Id != dto.Id)
            return ServiceResult<ProductDto>.Failure("A product with this SKU already exists.");

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.SKU = dto.SKU;
        entity.Price = dto.Price;
        entity.StockQuantity = dto.StockQuantity;
        entity.CategoryId = dto.CategoryId;
        entity.ImageUrl = dto.ImageUrl;
        entity.IsActive = dto.IsActive;

        _unitOfWork.Products.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Products.GetWithCategoryAsync(entity.Id);
        return ServiceResult<ProductDto>.Success(updated!.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.Products.GetByIdAsync(id);
        if (entity == null) return ServiceResult.Failure("Product not found.");

        _unitOfWork.Products.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult.Success();
    }
}

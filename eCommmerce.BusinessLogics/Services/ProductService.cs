using eCommmerce.BusinessLogics.Common;
using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using eCommmerce.BusinessLogics.Mapping;
using eCommmerce.BusinessLogics.Validators;
using eCommmerce.DataAccess.Interfaces;

namespace eCommmerce.BusinessLogics.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(
        IProductRepository productRepository,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _productRepository = productRepository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<ServiceResult<PagedResultDto<ProductDto>>> GetAllAsync(ProductFilterDto filter)
    {
        var products = await _productRepository.GetAllAsync();
        var query = products.AsQueryable();

        query = ApplyFilters(query, filter);
        query = ApplySorting(query, filter);

        var totalCount = query.Count();
        var items = query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToDto();

        var result = new PagedResultDto<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };

        return ServiceResult<PagedResultDto<ProductDto>>.Success(result);
    }

    public async Task<ServiceResult<ProductDto>> GetByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return ServiceResult<ProductDto>.Failure("Product not found.");

        return ServiceResult<ProductDto>.Success(product.ToDto());
    }

    public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var validationResult = _createValidator.Validate(dto);
        if (!validationResult.IsSuccess)
            return ServiceResult<ProductDto>.Failure(validationResult.Errors);

        var existingProduct = await _productRepository.GetBySKUAsync(dto.SKU);
        if (existingProduct != null)
            return ServiceResult<ProductDto>.Failure("A product with this SKU already exists.");

        var entity = dto.ToEntity();
        var createdProduct = await _productRepository.CreateAsync(entity);

        return ServiceResult<ProductDto>.Success(createdProduct.ToDto());
    }

    public async Task<ServiceResult<ProductDto>> UpdateAsync(UpdateProductDto dto)
    {
        var validationResult = _updateValidator.Validate(dto);
        if (!validationResult.IsSuccess)
            return ServiceResult<ProductDto>.Failure(validationResult.Errors);

        var existingProduct = await _productRepository.GetByIdAsync(dto.Id);
        if (existingProduct == null)
            return ServiceResult<ProductDto>.Failure("Product not found.");

        var productWithSameSKU = await _productRepository.GetBySKUAsync(dto.SKU);
        if (productWithSameSKU != null && productWithSameSKU.Id != dto.Id)
            return ServiceResult<ProductDto>.Failure("A product with this SKU already exists.");

        var entity = dto.ToEntity();
        var updatedProduct = await _productRepository.UpdateAsync(entity);

        return ServiceResult<ProductDto>.Success(updatedProduct!.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(Guid id)
    {
        var exists = await _productRepository.ExistsAsync(id);
        if (!exists)
            return ServiceResult.Failure("Product not found.");

        await _productRepository.DeleteAsync(id);
        return ServiceResult.Success();
    }

    public async Task<ServiceResult<IEnumerable<string>>> GetCategoriesAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var categories = products
            .Where(p => !string.IsNullOrWhiteSpace(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c);

        return ServiceResult<IEnumerable<string>>.Success(categories);
    }

    private static IQueryable<DataAccess.Entities.Product> ApplyFilters(
        IQueryable<DataAccess.Entities.Product> query,
        ProductFilterDto filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(searchTerm) ||
                p.SKU.ToLower().Contains(searchTerm) ||
                (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            query = query.Where(p =>
                p.Category != null &&
                p.Category.Equals(filter.Category, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(p => p.IsActive == filter.IsActive.Value);
        }

        return query;
    }

    private static IQueryable<DataAccess.Entities.Product> ApplySorting(
        IQueryable<DataAccess.Entities.Product> query,
        ProductFilterDto filter)
    {
        return filter.SortBy?.ToLower() switch
        {
            "name" => filter.SortDescending
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),
            "price" => filter.SortDescending
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),
            "sku" => filter.SortDescending
                ? query.OrderByDescending(p => p.SKU)
                : query.OrderBy(p => p.SKU),
            "category" => filter.SortDescending
                ? query.OrderByDescending(p => p.Category)
                : query.OrderBy(p => p.Category),
            "createdat" => filter.SortDescending
                ? query.OrderByDescending(p => p.CreatedAt)
                : query.OrderBy(p => p.CreatedAt),
            "stockquantity" => filter.SortDescending
                ? query.OrderByDescending(p => p.StockQuantity)
                : query.OrderBy(p => p.StockQuantity),
            _ => filter.SortDescending
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name)
        };
    }
}

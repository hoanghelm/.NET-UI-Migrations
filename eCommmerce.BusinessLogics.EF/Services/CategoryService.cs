using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Categories;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.BusinessLogics.EF.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheManager _cacheManager;

    public CategoryService(IUnitOfWork unitOfWork, ICacheManager cacheManager)
    {
        _unitOfWork = unitOfWork;
        _cacheManager = cacheManager;
    }

    public async Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _unitOfWork.Categories.Query().Include(c => c.Products).OrderBy(c => c.SortOrder).ToListAsync();
        return ServiceResult<IEnumerable<CategoryDto>>.Success(categories.ToDto());
    }

    public Task<ServiceResult<IEnumerable<CategoryDto>>> GetActiveAsync()
    {
        var cached = _cacheManager.GetCategories();
        if (cached != null)
            return Task.FromResult(ServiceResult<IEnumerable<CategoryDto>>.Success(cached));

        return GetAllActiveFallbackAsync();
    }

    private async Task<ServiceResult<IEnumerable<CategoryDto>>> GetAllActiveFallbackAsync()
    {
        var categories = await _unitOfWork.Categories.GetActiveAsync();
        return ServiceResult<IEnumerable<CategoryDto>>.Success(categories.ToDto());
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid id)
    {
        var category = await _unitOfWork.Categories.Query().Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category == null) return ServiceResult<CategoryDto>.Failure("Category not found.");
        return ServiceResult<CategoryDto>.Success(category.ToDto());
    }

    public async Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        var existing = await _unitOfWork.Categories.ExistsAsync(c => c.Name == dto.Name);
        if (existing) return ServiceResult<CategoryDto>.Failure("A category with this name already exists.");

        var entity = dto.ToEntity();
        await _unitOfWork.Categories.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        _cacheManager.InvalidateCategories();

        return ServiceResult<CategoryDto>.Success(entity.ToDto());
    }

    public async Task<ServiceResult<CategoryDto>> UpdateAsync(UpdateCategoryDto dto)
    {
        var entity = await _unitOfWork.Categories.GetByIdAsync(dto.Id);
        if (entity == null) return ServiceResult<CategoryDto>.Failure("Category not found.");

        var conflict = await _unitOfWork.Categories.ExistsAsync(c => c.Name == dto.Name && c.Id != dto.Id);
        if (conflict) return ServiceResult<CategoryDto>.Failure("A category with this name already exists.");

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.IsActive = dto.IsActive;
        entity.SortOrder = dto.SortOrder;

        _unitOfWork.Categories.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        _cacheManager.InvalidateCategories();

        return ServiceResult<CategoryDto>.Success(entity.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.Categories.GetByIdAsync(id);
        if (entity == null) return ServiceResult.Failure("Category not found.");

        _unitOfWork.Categories.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        _cacheManager.InvalidateCategories();

        return ServiceResult.Success();
    }
}

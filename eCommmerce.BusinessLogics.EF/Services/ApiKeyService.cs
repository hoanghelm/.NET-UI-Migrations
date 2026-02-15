using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.ApiKeys;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Helpers;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Services;

public class ApiKeyService : IApiKeyService
{
    private readonly IUnitOfWork _unitOfWork;

    public ApiKeyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<ApiKeyDto>> CreateAsync(Guid userId, CreateApiKeyDto dto)
    {
        var key = new ApiKey
        {
            Key = ApiKeyGenerator.Generate(),
            Name = dto.Name,
            UserId = userId,
            IsActive = true,
            ExpiresAt = dto.ExpiresInDays.HasValue
                ? DateTime.UtcNow.AddDays(dto.ExpiresInDays.Value)
                : null
        };

        await _unitOfWork.ApiKeys.AddAsync(key);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ApiKeyDto>.Success(new ApiKeyDto
        {
            Id = key.Id,
            Key = key.Key,
            Name = key.Name,
            IsActive = key.IsActive,
            CreatedAt = key.CreatedAt,
            ExpiresAt = key.ExpiresAt
        });
    }

    public async Task<ServiceResult<Guid>> ValidateAsync(string key)
    {
        var apiKey = await _unitOfWork.ApiKeys.GetByKeyAsync(key);
        if (apiKey == null || !apiKey.IsActive)
            return ServiceResult<Guid>.Failure("Invalid or inactive API key.");

        if (apiKey.ExpiresAt.HasValue && apiKey.ExpiresAt.Value < DateTime.UtcNow)
            return ServiceResult<Guid>.Failure("API key has expired.");

        apiKey.LastUsedAt = DateTime.UtcNow;
        _unitOfWork.ApiKeys.Update(apiKey);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<Guid>.Success(apiKey.UserId);
    }

    public async Task<ServiceResult<IEnumerable<ApiKeyDto>>> GetByUserIdAsync(Guid userId)
    {
        var keys = await _unitOfWork.ApiKeys.GetByUserIdAsync(userId);
        var dtos = keys.Select(k => new ApiKeyDto
        {
            Id = k.Id,
            Key = k.Key,
            Name = k.Name,
            IsActive = k.IsActive,
            CreatedAt = k.CreatedAt,
            ExpiresAt = k.ExpiresAt,
            LastUsedAt = k.LastUsedAt
        });

        return ServiceResult<IEnumerable<ApiKeyDto>>.Success(dtos);
    }

    public async Task<ServiceResult> RevokeAsync(Guid id)
    {
        var apiKey = await _unitOfWork.ApiKeys.GetByIdAsync(id);
        if (apiKey == null)
            return ServiceResult.Failure("API key not found.");

        apiKey.IsActive = false;
        _unitOfWork.ApiKeys.Update(apiKey);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult.Success();
    }
}

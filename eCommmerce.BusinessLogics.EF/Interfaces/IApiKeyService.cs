using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.ApiKeys;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IApiKeyService
{
    Task<ServiceResult<ApiKeyDto>> CreateAsync(Guid userId, CreateApiKeyDto dto);
    Task<ServiceResult<Guid>> ValidateAsync(string key);
    Task<ServiceResult<IEnumerable<ApiKeyDto>>> GetByUserIdAsync(Guid userId);
    Task<ServiceResult> RevokeAsync(Guid id);
}

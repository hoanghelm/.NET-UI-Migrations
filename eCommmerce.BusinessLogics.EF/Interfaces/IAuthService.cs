using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Auth;
using eCommmerce.BusinessLogics.EF.DTOs.Users;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<AuthResultDto>> LoginAsync(LoginDto dto);
    Task<ServiceResult<AuthResultDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<CurrentUserDto>> GetCurrentUserAsync(Guid userId);
}

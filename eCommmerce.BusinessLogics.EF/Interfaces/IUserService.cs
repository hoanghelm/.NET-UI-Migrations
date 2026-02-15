using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Users;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IUserService
{
    Task<ServiceResult<IEnumerable<UserDto>>> GetAllAsync();
    Task<ServiceResult<UserDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<UserDto>> GetByUsernameAsync(string username);
    Task<ServiceResult<UserDto>> CreateAsync(RegisterDto dto, Guid roleId);
    Task<ServiceResult<UserDto>> UpdateAsync(Guid id, string fullName, string email, Guid roleId, bool isActive);
    Task<ServiceResult> DeleteAsync(Guid id);
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.Common.Helpers;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<IEnumerable<UserDto>>> GetAllAsync()
    {
        var users = await _unitOfWork.Users.GetAllAsync();
        return ServiceResult<IEnumerable<UserDto>>.Success(users.ToDto());
    }

    public async Task<ServiceResult<UserDto>> GetByIdAsync(Guid id)
    {
        var user = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(id);
        if (user == null) return ServiceResult<UserDto>.Failure("User not found.");
        return ServiceResult<UserDto>.Success(user.ToDto());
    }

    public async Task<ServiceResult<UserDto>> GetByUsernameAsync(string username)
    {
        var user = await _unitOfWork.Users.GetByUsernameAsync(username);
        if (user == null) return ServiceResult<UserDto>.Failure("User not found.");
        return ServiceResult<UserDto>.Success(user.ToDto());
    }

    public async Task<ServiceResult<UserDto>> CreateAsync(RegisterDto dto, Guid roleId)
    {
        var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(dto.Username);
        if (existingUsername != null) return ServiceResult<UserDto>.Failure("Username already taken.");

        var existingEmail = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (existingEmail != null) return ServiceResult<UserDto>.Failure("Email already registered.");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            FullName = dto.FullName,
            RoleId = roleId,
            IsActive = true
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(user.Id);
        return ServiceResult<UserDto>.Success(created!.ToDto());
    }

    public async Task<ServiceResult<UserDto>> UpdateAsync(Guid id, string fullName, string email, Guid roleId, bool isActive)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null) return ServiceResult<UserDto>.Failure("User not found.");

        var emailConflict = await _unitOfWork.Users.GetByEmailAsync(email);
        if (emailConflict != null && emailConflict.Id != id)
            return ServiceResult<UserDto>.Failure("Email already registered.");

        user.FullName = fullName;
        user.Email = email;
        user.RoleId = roleId;
        user.IsActive = isActive;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(user.Id);
        return ServiceResult<UserDto>.Success(updated!.ToDto());
    }

    public async Task<ServiceResult> DeleteAsync(Guid id)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null) return ServiceResult.Failure("User not found.");

        _unitOfWork.Users.Delete(user);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult.Success();
    }
}

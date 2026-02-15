using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Auth;
using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.BusinessLogics.EF.Validators;
using eCommmerce.Common.Helpers;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.BusinessLogics.EF.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<RegisterDto> _registerValidator;

    public AuthService(IUnitOfWork unitOfWork, IValidator<RegisterDto> registerValidator)
    {
        _unitOfWork = unitOfWork;
        _registerValidator = registerValidator;
    }

    public async Task<ServiceResult<AuthResultDto>> LoginAsync(LoginDto dto)
    {
        var user = await _unitOfWork.Users.GetByUsernameAsync(dto.Username);
        if (user == null || !user.IsActive)
            return ServiceResult<AuthResultDto>.Success(new AuthResultDto { IsSuccess = false, ErrorMessage = "Invalid username or password." });

        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash))
            return ServiceResult<AuthResultDto>.Success(new AuthResultDto { IsSuccess = false, ErrorMessage = "Invalid username or password." });

        var userWithRole = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(user.Id);
        return ServiceResult<AuthResultDto>.Success(new AuthResultDto
        {
            IsSuccess = true,
            UserDto = userWithRole!.ToDto()
        });
    }

    public async Task<ServiceResult<AuthResultDto>> RegisterAsync(RegisterDto dto)
    {
        var validation = _registerValidator.Validate(dto);
        if (!validation.IsSuccess)
            return ServiceResult<AuthResultDto>.Failure(validation.Errors);

        var existingUsername = await _unitOfWork.Users.GetByUsernameAsync(dto.Username);
        if (existingUsername != null)
            return ServiceResult<AuthResultDto>.Failure("Username already taken.");

        var existingEmail = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
        if (existingEmail != null)
            return ServiceResult<AuthResultDto>.Failure("Email already registered.");

        var userRoleEntity = await _unitOfWork.Users.Query()
            .Include(u => u.Role)
            .Select(u => u.Role)
            .FirstOrDefaultAsync(r => r.Name == "User");

        if (userRoleEntity == null)
            return ServiceResult<AuthResultDto>.Failure("User role not configured.");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            FullName = dto.FullName,
            RoleId = userRoleEntity.Id,
            IsActive = true
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(user.Id);
        return ServiceResult<AuthResultDto>.Success(new AuthResultDto
        {
            IsSuccess = true,
            UserDto = created!.ToDto()
        });
    }

    public async Task<ServiceResult<CurrentUserDto>> GetCurrentUserAsync(Guid userId)
    {
        var user = await _unitOfWork.Users.GetWithRoleAndPermissionsAsync(userId);
        if (user == null)
            return ServiceResult<CurrentUserDto>.Failure("User not found.");

        var permissions = user.Role?.RolePermissions?.Select(rp => rp.Permission.Code).ToList() ?? new List<string>();

        return ServiceResult<CurrentUserDto>.Success(new CurrentUserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role?.Name ?? string.Empty,
            Permissions = permissions,
            IsAuthenticated = true
        });
    }
}

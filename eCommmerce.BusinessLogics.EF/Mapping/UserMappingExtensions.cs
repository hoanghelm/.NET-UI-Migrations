using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Mapping;

public static class UserMappingExtensions
{
    public static UserDto ToDto(this User entity) => new()
    {
        Id = entity.Id,
        Username = entity.Username,
        Email = entity.Email,
        FullName = entity.FullName,
        RoleName = entity.Role?.Name ?? string.Empty,
        RoleId = entity.RoleId,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt,
        Permissions = entity.Role?.RolePermissions?.Select(rp => rp.Permission.Code).ToList() ?? new()
    };

    public static IEnumerable<UserDto> ToDto(this IEnumerable<User> entities)
        => entities.Select(e => e.ToDto());
}

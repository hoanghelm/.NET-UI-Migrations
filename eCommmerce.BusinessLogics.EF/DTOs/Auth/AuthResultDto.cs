using eCommmerce.BusinessLogics.EF.DTOs.Users;

namespace eCommmerce.BusinessLogics.EF.DTOs.Auth;

public class AuthResultDto
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public UserDto? UserDto { get; set; }
}

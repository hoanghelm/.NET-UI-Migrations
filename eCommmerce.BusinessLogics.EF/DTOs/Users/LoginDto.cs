using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.Users;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

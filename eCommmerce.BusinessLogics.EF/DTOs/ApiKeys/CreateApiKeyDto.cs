using System.ComponentModel.DataAnnotations;

namespace eCommmerce.BusinessLogics.EF.DTOs.ApiKeys;

public class CreateApiKeyDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public int? ExpiresInDays { get; set; }
}

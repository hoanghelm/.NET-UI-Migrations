using System.Security.Claims;
using eCommmerce.Common.Constants;

namespace eCommmerce.Common.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }

    public static string? GetUsername(this ClaimsPrincipal principal)
        => principal.FindFirst(ClaimTypes.Name)?.Value;

    public static string? GetEmail(this ClaimsPrincipal principal)
        => principal.FindFirst(ClaimTypes.Email)?.Value;

    public static string? GetFullName(this ClaimsPrincipal principal)
        => principal.FindFirst(AppConstants.FullNameClaimType)?.Value;

    public static string? GetRole(this ClaimsPrincipal principal)
        => principal.FindFirst(ClaimTypes.Role)?.Value;

    public static bool HasPermission(this ClaimsPrincipal principal, string permissionCode)
        => principal.HasClaim(AppConstants.PermissionClaimType, permissionCode);
}

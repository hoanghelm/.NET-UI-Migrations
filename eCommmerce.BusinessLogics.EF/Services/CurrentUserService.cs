using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Extensions;
using Microsoft.AspNetCore.Http;

namespace eCommmerce.BusinessLogics.EF.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private System.Security.Claims.ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public Guid? UserId => User?.GetUserId();
    public string? Username => User?.GetUsername();
    public string? Email => User?.GetEmail();
    public string? FullName => User?.GetFullName();
    public string? Role => User?.GetRole();
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public bool HasPermission(string permissionCode)
        => User?.HasPermission(permissionCode) ?? false;
}

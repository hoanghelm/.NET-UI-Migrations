using System.Security.Claims;
using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using eCommmerce.Common.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
        => ToResponse(await _authService.GetCurrentUserAsync(CurrentUserId));
}

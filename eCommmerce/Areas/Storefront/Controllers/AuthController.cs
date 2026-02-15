using System.Security.Claims;
using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Storefront.Controllers;

[Area("Storefront")]
[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _authService.LoginAsync(dto);
        if (!result.IsSuccess || !result.Data!.IsSuccess)
        {
            ModelState.AddModelError("", result.Data?.ErrorMessage ?? result.Errors.FirstOrDefault() ?? "Login failed.");
            return View(dto);
        }

        await SignInUser(result.Data.UserDto!);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectByRole(result.Data.UserDto!.RoleName);
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _authService.RegisterAsync(dto);
        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error);
            return View(dto);
        }

        await SignInUser(result.Data!.UserDto!);
        return RedirectByRole(result.Data.UserDto!.RoleName);
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => View();

    private async Task SignInUser(UserDto user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.RoleName ?? string.Empty),
            new(AppConstants.FullNameClaimType, user.FullName)
        };

        if (user.Permissions != null)
        {
            foreach (var perm in user.Permissions)
                claims.Add(new Claim(AppConstants.PermissionClaimType, perm));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
    }

    private IActionResult RedirectByRole(string? role)
    {
        return role switch
        {
            "Admin" or "Manager" or "Warehouse" => RedirectToAction("Index", "Dashboard", new { area = "Backoffice" }),
            _ => RedirectToAction("Index", "Home", new { area = "Storefront" })
        };
    }
}

using Microsoft.AspNetCore.Authentication.Cookies;

namespace eCommmerce.Auth;

public static class CookieAuthenticationSetup
{
    public static IServiceCollection AddCookieAuth(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/storefront/auth/login";
                options.AccessDeniedPath = "/storefront/auth/access-denied";
                options.LogoutPath = "/storefront/auth/logout";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.Cookie.Name = "eCommerce.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

        return services;
    }
}

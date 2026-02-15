using eCommmerce.Common.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Index", "Home", new { area = "Storefront" });

        var role = User.GetRole();

        return role switch
        {
            "Admin" or "Manager" or "Warehouse" => RedirectToAction("Index", "Dashboard", new { area = "Backoffice" }),
            _ => RedirectToAction("Index", "Home", new { area = "Storefront" })
        };
    }
}

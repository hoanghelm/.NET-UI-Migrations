using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize(Roles = "Admin,Manager")]
public class CategoryManagementController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Create() => View();

    public IActionResult Edit(Guid id)
    {
        ViewBag.CategoryId = id;
        return View();
    }
}

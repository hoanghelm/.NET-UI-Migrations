using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize(Roles = "Manager,Warehouse,Admin")]
public class DashboardController : Controller
{
    public IActionResult Index() => View();
}

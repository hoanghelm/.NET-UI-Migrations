using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    public IActionResult Index() => View();
}

using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize(Policy = PolicyNames.CanViewReports)]
public class ReportController : Controller
{
    public IActionResult Index() => View();
}

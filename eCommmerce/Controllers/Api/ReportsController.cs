using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/reports")]
[Authorize(Policy = PolicyNames.CanViewReports)]
public class ReportsController : BaseApiController
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardStats()
        => ToResponse(await _reportService.GetDashboardStatsAsync());
}

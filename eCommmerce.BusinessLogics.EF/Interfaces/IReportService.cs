using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Reports;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IReportService
{
    Task<ServiceResult<DashboardStatsDto>> GetDashboardStatsAsync();
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Reports;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.BusinessLogics.EF.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<DashboardStatsDto>> GetDashboardStatsAsync()
    {
        var products = _unitOfWork.Products.Query();
        var orders = _unitOfWork.PurchaseRequests.Query();
        var users = _unitOfWork.Users.Query();

        var stats = new DashboardStatsDto
        {
            TotalProducts = await products.CountAsync(),
            ActiveProducts = await products.CountAsync(p => p.IsActive),
            TotalOrders = await orders.CountAsync(),
            PendingOrders = await orders.CountAsync(o => o.Status == OrderStatus.Pending),
            VerifiedOrders = await orders.CountAsync(o => o.Status == OrderStatus.Verified),
            ApprovedOrders = await orders.CountAsync(o => o.Status == OrderStatus.Approved),
            CompletedOrders = await orders.CountAsync(o => o.Status == OrderStatus.Completed),
            RejectedOrders = await orders.CountAsync(o => o.Status == OrderStatus.Rejected),
            TotalRevenue = await orders
                .Where(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Approved)
                .SumAsync(o => o.TotalAmount),
            TotalUsers = await users.CountAsync(),
            LowStockProducts = await products.CountAsync(p => p.IsActive && p.StockQuantity < 10)
        };

        return ServiceResult<DashboardStatsDto>.Success(stats);
    }
}

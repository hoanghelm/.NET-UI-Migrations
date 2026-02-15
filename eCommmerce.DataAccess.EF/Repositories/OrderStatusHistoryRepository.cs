using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Repositories;

public class OrderStatusHistoryRepository : Repository<OrderStatusHistory>, IOrderStatusHistoryRepository
{
    public OrderStatusHistoryRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<OrderStatusHistory>> GetByOrderIdAsync(Guid orderId)
    {
        return await _dbSet
            .Include(x => x.ChangedByUser)
            .Where(x => x.PurchaseRequestId == orderId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
    }
}

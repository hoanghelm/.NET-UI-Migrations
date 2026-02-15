using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Repositories;

public class PurchaseRequestRepository : Repository<PurchaseRequest>, IPurchaseRequestRepository
{
    public PurchaseRequestRepository(AppDbContext context) : base(context) { }

    public async Task<PurchaseRequest?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Include(x => x.StatusHistory)
            .Include(x => x.Requester)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<PurchaseRequest>> GetByRequesterIdAsync(Guid requesterId)
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Where(x => x.RequesterId == requesterId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PurchaseRequest>> GetByStatusAsync(OrderStatus status)
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Include(x => x.Requester)
            .Where(x => x.Status == status)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PurchaseRequest>> GetPendingForWarehouseAsync()
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Include(x => x.Requester)
            .Where(x => x.Status == OrderStatus.Pending)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PurchaseRequest>> GetVerifiedForManagerAsync()
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .Include(x => x.Requester)
            .Where(x => x.Status == OrderStatus.Verified)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}

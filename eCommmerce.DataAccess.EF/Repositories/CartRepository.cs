using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Repositories;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(AppDbContext context) : base(context) { }

    public async Task<Cart?> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(x => x.Items)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.UserId == userId);
    }
}

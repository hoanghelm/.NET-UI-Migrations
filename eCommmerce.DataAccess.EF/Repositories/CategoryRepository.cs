using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ToListAsync();
    }
}

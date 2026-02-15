using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<Product?> GetBySKUAsync(string sku)
    {
        return await _dbSet
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.SKU == sku);
    }

    public async Task<Product?> GetWithCategoryAsync(Guid id)
    {
        return await _dbSet
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public IQueryable<Product> SearchAsync(string term)
    {
        return _dbSet
            .Include(x => x.Category)
            .Where(x => x.Name.Contains(term) || x.SKU.Contains(term) || (x.Description != null && x.Description.Contains(term)));
    }
}

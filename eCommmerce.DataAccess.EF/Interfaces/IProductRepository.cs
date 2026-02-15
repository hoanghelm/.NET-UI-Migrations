using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySKUAsync(string sku);
    Task<Product?> GetWithCategoryAsync(Guid id);
    IQueryable<Product> SearchAsync(string term);
}

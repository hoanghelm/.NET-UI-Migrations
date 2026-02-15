using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetActiveAsync();
}

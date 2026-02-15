using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetByUserIdAsync(Guid userId);
}

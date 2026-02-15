using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface IOrderStatusHistoryRepository : IRepository<OrderStatusHistory>
{
    Task<IEnumerable<OrderStatusHistory>> GetByOrderIdAsync(Guid orderId);
}

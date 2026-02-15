using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface IPurchaseRequestRepository : IRepository<PurchaseRequest>
{
    Task<PurchaseRequest?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<PurchaseRequest>> GetByRequesterIdAsync(Guid requesterId);
    Task<IEnumerable<PurchaseRequest>> GetByStatusAsync(OrderStatus status);
    Task<IEnumerable<PurchaseRequest>> GetPendingForWarehouseAsync();
    Task<IEnumerable<PurchaseRequest>> GetVerifiedForManagerAsync();
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Orders;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface IOrderService
{
    Task<ServiceResult<PurchaseRequestDto>> CreateFromCartAsync(Guid userId, CreatePurchaseRequestDto dto);
    Task<ServiceResult<PurchaseRequestDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetByRequesterAsync(Guid userId);
    Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetPendingForWarehouseAsync();
    Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetVerifiedForManagerAsync();
    Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetAllAsync();
}

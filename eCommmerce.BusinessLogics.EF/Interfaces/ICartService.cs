using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Cart;

namespace eCommmerce.BusinessLogics.EF.Interfaces;

public interface ICartService
{
    Task<ServiceResult<CartDto>> GetCartAsync(Guid userId);
    Task<ServiceResult<CartDto>> AddItemAsync(Guid userId, AddToCartDto dto);
    Task<ServiceResult<CartDto>> UpdateItemAsync(Guid userId, UpdateCartItemDto dto);
    Task<ServiceResult> RemoveItemAsync(Guid userId, Guid cartItemId);
    Task<ServiceResult> ClearCartAsync(Guid userId);
}

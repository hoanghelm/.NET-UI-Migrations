using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Cart;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;

namespace eCommmerce.BusinessLogics.EF.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<CartDto>> GetCartAsync(Guid userId)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
            cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        }
        return ServiceResult<CartDto>.Success(cart!.ToDto());
    }

    public async Task<ServiceResult<CartDto>> AddItemAsync(Guid userId, AddToCartDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null) return ServiceResult<CartDto>.Failure("Product not found.");
        if (!product.IsActive) return ServiceResult<CartDto>.Failure("Product is not available.");
        if (product.StockQuantity < dto.Quantity) return ServiceResult<CartDto>.Failure("Insufficient stock.");

        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
            cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        }

        var existingItem = cart!.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            _unitOfWork.Carts.Update(cart);
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            cart.Items.Add(cartItem);
        }

        await _unitOfWork.SaveChangesAsync();
        cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        return ServiceResult<CartDto>.Success(cart!.ToDto());
    }

    public async Task<ServiceResult<CartDto>> UpdateItemAsync(Guid userId, UpdateCartItemDto dto)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null) return ServiceResult<CartDto>.Failure("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.Id == dto.CartItemId);
        if (item == null) return ServiceResult<CartDto>.Failure("Cart item not found.");

        var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
        if (product != null && product.StockQuantity < dto.Quantity)
            return ServiceResult<CartDto>.Failure("Insufficient stock.");

        item.Quantity = dto.Quantity;
        await _unitOfWork.SaveChangesAsync();

        cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        return ServiceResult<CartDto>.Success(cart!.ToDto());
    }

    public async Task<ServiceResult> RemoveItemAsync(Guid userId, Guid cartItemId)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null) return ServiceResult.Failure("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (item == null) return ServiceResult.Failure("Cart item not found.");

        cart.Items.Remove(item);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ClearCartAsync(Guid userId)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null) return ServiceResult.Success();

        cart.Items.Clear();
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult.Success();
    }
}

using eCommmerce.BusinessLogics.EF.Common;
using eCommmerce.BusinessLogics.EF.DTOs.Orders;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Mapping;
using eCommmerce.Common.Enums;
using eCommmerce.DataAccess.EF.Entities;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.BusinessLogics.EF.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public OrderService(IUnitOfWork unitOfWork, IEmailService emailService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
    }

    public async Task<ServiceResult<PurchaseRequestDto>> CreateFromCartAsync(Guid userId, CreatePurchaseRequestDto dto)
    {
        var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            return ServiceResult<PurchaseRequestDto>.Failure("Cart is empty.");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var order = new PurchaseRequest
            {
                RequesterId = userId,
                Status = OrderStatus.Pending,
                Notes = dto.Notes,
                TotalAmount = cart.Items.Sum(i => i.Product.Price * i.Quantity)
            };

            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for '{cartItem.Product.Name}'.");

                order.Items.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price
                });
            }

            await _unitOfWork.PurchaseRequests.AddAsync(order);

            await _unitOfWork.OrderStatusHistory.AddAsync(new OrderStatusHistory
            {
                PurchaseRequestId = order.Id,
                FromStatus = OrderStatus.Pending,
                ToStatus = OrderStatus.Pending,
                ChangedByUserId = userId,
                Notes = "Order submitted"
            });

            cart.Items.Clear();
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var created = await _unitOfWork.PurchaseRequests.GetWithDetailsAsync(order.Id);
            return ServiceResult<PurchaseRequestDto>.Success(created!.ToDto());
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return ServiceResult<PurchaseRequestDto>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult<PurchaseRequestDto>> GetByIdAsync(Guid id)
    {
        var order = await _unitOfWork.PurchaseRequests.GetWithDetailsAsync(id);
        if (order == null) return ServiceResult<PurchaseRequestDto>.Failure("Order not found.");
        return ServiceResult<PurchaseRequestDto>.Success(order.ToDto());
    }

    public async Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetByRequesterAsync(Guid userId)
    {
        var orders = await _unitOfWork.PurchaseRequests.GetByRequesterIdAsync(userId);
        return ServiceResult<IEnumerable<PurchaseRequestListDto>>.Success(orders.Select(o => o.ToListDto()));
    }

    public async Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetPendingForWarehouseAsync()
    {
        var orders = await _unitOfWork.PurchaseRequests.GetPendingForWarehouseAsync();
        return ServiceResult<IEnumerable<PurchaseRequestListDto>>.Success(orders.Select(o => o.ToListDto()));
    }

    public async Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetVerifiedForManagerAsync()
    {
        var orders = await _unitOfWork.PurchaseRequests.GetVerifiedForManagerAsync();
        return ServiceResult<IEnumerable<PurchaseRequestListDto>>.Success(orders.Select(o => o.ToListDto()));
    }

    public async Task<ServiceResult<IEnumerable<PurchaseRequestListDto>>> GetAllAsync()
    {
        var orders = await _unitOfWork.PurchaseRequests.Query()
            .Include(o => o.Requester)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return ServiceResult<IEnumerable<PurchaseRequestListDto>>.Success(orders.Select(o => o.ToListDto()));
    }
}

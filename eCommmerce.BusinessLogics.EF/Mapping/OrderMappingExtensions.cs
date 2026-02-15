using eCommmerce.BusinessLogics.EF.DTOs.Orders;
using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.BusinessLogics.EF.Mapping;

public static class OrderMappingExtensions
{
    public static PurchaseRequestDto ToDto(this PurchaseRequest entity) => new()
    {
        Id = entity.Id,
        RequesterId = entity.RequesterId,
        RequesterName = entity.Requester?.FullName ?? string.Empty,
        RequesterEmail = entity.Requester?.Email ?? string.Empty,
        Status = entity.Status.ToString(),
        TotalAmount = entity.TotalAmount,
        Notes = entity.Notes,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt,
        Items = entity.Items?.Select(i => i.ToDto()).ToList() ?? new(),
        StatusHistory = entity.StatusHistory?.OrderBy(h => h.CreatedAt).Select(h => h.ToDto()).ToList() ?? new()
    };

    public static PurchaseRequestListDto ToListDto(this PurchaseRequest entity) => new()
    {
        Id = entity.Id,
        RequesterName = entity.Requester?.FullName ?? string.Empty,
        Status = entity.Status.ToString(),
        TotalAmount = entity.TotalAmount,
        ItemCount = entity.Items?.Count ?? 0,
        CreatedAt = entity.CreatedAt
    };

    public static OrderItemDto ToDto(this OrderItem entity) => new()
    {
        Id = entity.Id,
        ProductId = entity.ProductId,
        ProductName = entity.Product?.Name ?? string.Empty,
        ProductSKU = entity.Product?.SKU ?? string.Empty,
        Quantity = entity.Quantity,
        UnitPrice = entity.UnitPrice
    };

    public static OrderStatusHistoryDto ToDto(this OrderStatusHistory entity) => new()
    {
        Id = entity.Id,
        FromStatus = entity.FromStatus.ToString(),
        ToStatus = entity.ToStatus.ToString(),
        ChangedByUserName = entity.ChangedByUser?.FullName ?? string.Empty,
        Notes = entity.Notes,
        ChangedAt = entity.CreatedAt
    };
}

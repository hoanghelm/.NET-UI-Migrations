namespace eCommmerce.DataAccess.EF.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IUserRepository Users { get; }
    ICategoryRepository Categories { get; }
    ICartRepository Carts { get; }
    IPurchaseRequestRepository PurchaseRequests { get; }
    IOrderStatusHistoryRepository OrderStatusHistory { get; }
    IAuditLogRepository AuditLogs { get; }
    IApiKeyRepository ApiKeys { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}

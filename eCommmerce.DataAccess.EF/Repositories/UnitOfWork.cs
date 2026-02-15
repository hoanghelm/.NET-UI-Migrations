using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace eCommmerce.DataAccess.EF.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    private IProductRepository? _products;
    private IUserRepository? _users;
    private ICategoryRepository? _categories;
    private ICartRepository? _carts;
    private IPurchaseRequestRepository? _purchaseRequests;
    private IOrderStatusHistoryRepository? _orderStatusHistory;
    private IAuditLogRepository? _auditLogs;
    private IApiKeyRepository? _apiKeys;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products =>
        _products ??= new ProductRepository(_context);

    public IUserRepository Users =>
        _users ??= new UserRepository(_context);

    public ICategoryRepository Categories =>
        _categories ??= new CategoryRepository(_context);

    public ICartRepository Carts =>
        _carts ??= new CartRepository(_context);

    public IPurchaseRequestRepository PurchaseRequests =>
        _purchaseRequests ??= new PurchaseRequestRepository(_context);

    public IOrderStatusHistoryRepository OrderStatusHistory =>
        _orderStatusHistory ??= new OrderStatusHistoryRepository(_context);

    public IAuditLogRepository AuditLogs =>
        _auditLogs ??= new AuditLogRepository(_context);

    public IApiKeyRepository ApiKeys =>
        _apiKeys ??= new ApiKeyRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return await _context.SaveChangesAsync(ct);
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}

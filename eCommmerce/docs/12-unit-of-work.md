# Topics 12: Unit of Work

[← Previous: Repository Pattern](./11-repository-pattern.md) | [Back to Index](./README.md) | [Next: Migrations & Data Seeding →](./13-migrations-seeding.md)

---

## What Problem Does Unit of Work Solve?

Imagine approving an order: you need to deduct stock from products AND update the order status AND log the status change. If you save after each step and something fails halfway, you end up with inconsistent data -- stock deducted but order not updated.

Unit of Work coordinates multiple repositories so they share a single `DbContext` and you call `SaveChangesAsync` once. Either everything saves, or nothing does.

## The Interface

```csharp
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
```

See: `../../eCommmerce.DataAccess.EF/Interfaces/IUnitOfWork.cs`

All repositories in one place, plus `SaveChangesAsync` and explicit transaction methods. Services inject `IUnitOfWork` instead of individual repositories.

## The Implementation

```csharp
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    private IProductRepository? _products;
    private IUserRepository? _users;
    // ... other repository fields

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products =>
        _products ??= new ProductRepository(_context);

    public IUserRepository Users =>
        _users ??= new UserRepository(_context);
```

See: `../../eCommmerce.DataAccess.EF/Repositories/UnitOfWork.cs`

The `??=` pattern is lazy initialization -- repositories are only created when first accessed. All of them share the same `_context`, which is the key. When you call `AddAsync` on `Products` and `AddAsync` on `OrderStatusHistory`, both changes are tracked by the same DbContext.

## SaveChangesAsync

```csharp
public async Task<int> SaveChangesAsync(CancellationToken ct = default)
{
    return await _context.SaveChangesAsync(ct);
}
```

One call. All tracked changes across all repositories are written to the database in a single transaction. If any of them fails, none of them persist.

## Explicit Transactions

For operations that need even more control, the Unit of Work supports explicit transactions:

```csharp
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
```

You'd use this when you need to make multiple `SaveChangesAsync` calls but still want the ability to roll everything back if a later step fails.

## How Services Use It

Here's how `ProductService.CreateAsync` uses the Unit of Work:

```csharp
public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
{
    var validation = _createValidator.Validate(dto);
    if (!validation.IsSuccess) return ServiceResult<ProductDto>.Failure(validation.Errors);

    var existing = await _unitOfWork.Products.GetBySKUAsync(dto.SKU);
    if (existing != null)
        return ServiceResult<ProductDto>.Failure("A product with this SKU already exists.");

    var entity = dto.ToEntity();
    await _unitOfWork.Products.AddAsync(entity);
    await _unitOfWork.SaveChangesAsync();

    var created = await _unitOfWork.Products.GetWithCategoryAsync(entity.Id);
    return ServiceResult<ProductDto>.Success(created!.ToDto());
}
```

See: `../../eCommmerce.BusinessLogics.EF/Services/ProductService.cs`

The service validates, checks for duplicates, adds the entity, and saves -- all through `_unitOfWork`. If you needed to also log an audit entry, you'd just add it before `SaveChangesAsync` and both would save atomically.

## Why This Matters

Without Unit of Work, each repository would have its own `SaveChanges` and you'd lose the ability to coordinate writes. With it, you get:

- **Atomicity** -- all changes save together or not at all
- **Single entry point** -- one `SaveChangesAsync` call per operation
- **Shared context** -- all repositories see the same tracked entities
- **Clean disposal** -- `IDisposable` ensures the context is cleaned up properly

---

[← Previous: Repository Pattern](./11-repository-pattern.md) | [Back to Index](./README.md) | [Next: Migrations & Data Seeding →](./13-migrations-seeding.md)

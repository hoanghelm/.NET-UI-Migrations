# Topics 11: Repository Pattern

[← Previous: Entity Framework Core & PostgreSQL](./10-entity-framework-setup.md) | [Back to Index](./README.md) | [Next: Unit of Work →](./12-unit-of-work.md)

---

## Why Abstract Data Access?

You could just inject `AppDbContext` directly into your services and call `_context.Products.Where(...)` everywhere. It works. But there are problems:

- **Testability** -- mocking a full DbContext is painful. Mocking an `IProductRepository` is trivial.
- **Swappability** -- if you switch from EF Core to Dapper or a different database, you only change the repository implementations.
- **Single responsibility** -- data access logic stays in one place, not scattered across services.

The repository pattern wraps your data access behind an interface. Services don't know or care that EF Core exists.

## The Generic Repository Interface

This project defines a generic `IRepository<T>` that covers common operations every entity needs:

```csharp
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> Query();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
}
```

See: `../../eCommmerce.DataAccess.EF/Interfaces/IRepository.cs`

One interface, works for `Product`, `User`, `Category` -- anything. The `Query()` method returns `IQueryable<T>`, which lets you compose complex queries in services while still keeping the plumbing in the repository.

## The Generic Repository Implementation

The implementation is straightforward -- it wraps a `DbSet<T>`:

```csharp
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
        => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();

    public IQueryable<T> Query()
        => _dbSet.AsQueryable();

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);
}
```

See: `../../eCommmerce.DataAccess.EF/Repositories/Repository.cs`

Notice that `Add` is async (because `FindAsync` under the hood), but `Update` and `Delete` are synchronous -- they just mark the entity's state in the change tracker. The actual database call happens when you call `SaveChangesAsync` on the Unit of Work.

## Specialized Repositories

The generic repo handles CRUD, but sometimes you need entity-specific queries. That's where specialized repositories come in:

```csharp
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySKUAsync(string sku);
    Task<Product?> GetWithCategoryAsync(Guid id);
    IQueryable<Product> SearchAsync(string term);
}
```

See: `../../eCommmerce.DataAccess.EF/Interfaces/IProductRepository.cs`

The implementation extends the generic `Repository<Product>` and adds those methods:

```csharp
public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<Product?> GetBySKUAsync(string sku)
    {
        return await _dbSet
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.SKU == sku);
    }

    public async Task<Product?> GetWithCategoryAsync(Guid id)
    {
        return await _dbSet
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public IQueryable<Product> SearchAsync(string term)
    {
        return _dbSet
            .Include(x => x.Category)
            .Where(x => x.Name.Contains(term) || x.SKU.Contains(term));
    }
}
```

See: `../../eCommmerce.DataAccess.EF/Repositories/ProductRepository.cs`

The pattern: generic interface for common stuff, specialized interface for entity-specific queries. The implementation inherits from the generic one so you don't repeat CRUD code.

## How Services Use Repositories

Services never touch `AppDbContext` directly. They work through the Unit of Work (covered in the next topic), which exposes repositories:

```csharp
// In ProductService
var product = await _unitOfWork.Products.GetWithCategoryAsync(id);
if (product == null)
    return ServiceResult<ProductDto>.Failure("Product not found.");

return ServiceResult<ProductDto>.Success(product.ToDto());
```

See: `../../eCommmerce.BusinessLogics.EF/Services/ProductService.cs`

The service doesn't know about `DbSet<Product>` or `Include()` or any EF Core details. It calls `GetWithCategoryAsync` and gets back a `Product` with its `Category` loaded. Clean.

---

[← Previous: Entity Framework Core & PostgreSQL](./10-entity-framework-setup.md) | [Back to Index](./README.md) | [Next: Unit of Work →](./12-unit-of-work.md)

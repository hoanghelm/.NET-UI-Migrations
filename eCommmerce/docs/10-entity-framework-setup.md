# Topics 10: Entity Framework Core & PostgreSQL

[← Previous: Model Binding & Validation](./09-model-validation.md) | [Back to Index](./README.md) | [Next: Repository Pattern →](./11-repository-pattern.md)

---

## What is EF Core?

Entity Framework Core is an ORM (Object-Relational Mapper). Instead of writing raw SQL, you work with C# classes and LINQ. EF Core translates your C# queries into SQL and maps the results back to objects.

```
C# code:                          Generated SQL:
_context.Products                  SELECT * FROM "Products"
  .Where(p => p.Price > 50)        WHERE "Price" > 50
  .OrderBy(p => p.Name)            ORDER BY "Name"
  .ToListAsync();
```

## Defining Entities

Every database table starts as a C# class. In this project, all entities inherit from `BaseEntity`:

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```

See: `../../eCommmerce.DataAccess.EF/Entities/BaseEntity.cs`

Then the `Product` entity adds its own properties and navigation properties:

```csharp
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SKU { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public Guid? CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public Category? Category { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
```

See: `../../eCommmerce.DataAccess.EF/Entities/Product.cs`

Notice: `CategoryId` is the foreign key. `Category` is the navigation property -- EF Core uses this to generate JOINs.

## Entity Configuration with Fluent API

Instead of cluttering your entity classes with EF attributes, use `IEntityTypeConfiguration<T>` to define database constraints separately:

```csharp
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.SKU).IsUnique();
        builder.Property(x => x.SKU).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .IsRequired(false);
    }
}
```

See: `../../eCommmerce.DataAccess.EF/Configurations/ProductConfiguration.cs`

This tells EF Core: SKU must be unique, Price needs precision of 18,2, Category is optional. Clean separation -- the entity class stays simple, the configuration handles the database details.

## The DbContext

`AppDbContext` is the central piece. It holds all your `DbSet<T>` properties (one per table) and loads all configurations automatically:

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    // ... more DbSets

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

See: `../../eCommmerce.DataAccess.EF/Data/AppDbContext.cs`

`ApplyConfigurationsFromAssembly` scans for all classes implementing `IEntityTypeConfiguration<T>` and applies them -- no need to register each one manually.

The context also overrides `SaveChangesAsync` to auto-set timestamps:

```csharp
public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    foreach (var entry in ChangeTracker.Entries<BaseEntity>())
    {
        switch (entry.State)
        {
            case EntityState.Added:
                entry.Entity.CreatedAt = DateTime.UtcNow;
                break;
            case EntityState.Modified:
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                break;
        }
    }
    return base.SaveChangesAsync(cancellationToken);
}
```

Every time you save, `CreatedAt` and `UpdatedAt` are handled for you. No need to remember to set them in every service method.

## Connection String

In `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce_demo;Username=postgres;Password=postgres"
  }
}
```

See: `../../eCommmerce/appsettings.json`

## Registering DbContext

The DbContext gets registered in the data access layer's DI extension:

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
```

See: `../../eCommmerce.DataAccess.EF/DependencyInjection.cs`

And `Program.cs` kicks it off by reading the connection string and calling the extension method:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddBusinessLogicsEF(connectionString);
```

See: `../../eCommmerce/Program.cs`

`AddBusinessLogicsEF` internally calls `AddDataAccessEF`, which registers the DbContext. One call wires up the entire data layer.

---

[← Previous: Model Binding & Validation](./09-model-validation.md) | [Back to Index](./README.md) | [Next: Repository Pattern →](./11-repository-pattern.md)

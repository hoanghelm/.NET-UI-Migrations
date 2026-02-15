# Topics 14: Dependency Injection

[← Previous: Migrations & Data Seeding](./13-migrations-seeding.md) | [Back to Index](./README.md) | [Next: Service Layer Pattern →](./15-service-layer.md)

---

## What is Dependency Injection?

Instead of a class creating its own dependencies, they get **injected** from the outside. This makes your code loosely coupled and testable.

Without DI:
```csharp
public class ProductService
{
    private readonly ProductRepository _repo = new ProductRepository(new AppDbContext(...));
    // tightly coupled, impossible to test in isolation
}
```

With DI:
```csharp
public class ProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;  // injected, can be mocked for testing
    }
}
```

The class declares what it needs through its constructor. The DI container provides the concrete implementations at runtime.

## The Three Lifetimes

When you register a service, you choose how long instances live:

| Lifetime | Behavior | Use For |
|----------|----------|---------|
| **Transient** | New instance every time it's requested | Lightweight, stateless services |
| **Scoped** | One instance per HTTP request | DbContext, repositories, services |
| **Singleton** | One instance for the entire app lifetime | Caches, configuration, background services |

**Scoped** is the most common in web apps. One `AppDbContext` per request means all repositories in that request share the same context and transaction scope.

## Service Registration in This Project

The project uses extension methods to organize registrations by layer. Here's the data access layer:

```csharp
public static IServiceCollection AddDataAccessEF(this IServiceCollection services, string connectionString)
{
    services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<IProductRepository, ProductRepository>();
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<ICategoryRepository, CategoryRepository>();
    // ... more repositories

    return services;
}
```

See: `../../eCommmerce.DataAccess.EF/DependencyInjection.cs`

And the business logic layer registers services, validators, and workflow steps:

```csharp
public static IServiceCollection AddBusinessLogicsEF(this IServiceCollection services, string connectionString)
{
    services.AddDataAccessEF(connectionString);
    services.AddMemoryCache();

    services.AddScoped<IProductService, ProductService>();
    services.AddScoped<ICategoryService, CategoryService>();
    services.AddScoped<IOrderService, OrderService>();
    services.AddScoped<IOrderWorkflowService, OrderWorkflowService>();
    // ... more services

    services.AddSingleton<ICacheManager, CacheManager>();

    services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
    services.AddScoped<IValidator<RegisterDto>, RegisterValidator>();

    services.AddScoped<IWorkflowStep, VerifyOrderStep>();
    services.AddScoped<IWorkflowStep, ApproveOrderStep>();
    services.AddScoped<IWorkflowStep, RejectOrderStep>();

    return services;
}
```

See: `../../eCommmerce.BusinessLogics.EF/DependencyInjection.cs`

Notice `CacheManager` is `Singleton` -- one cache for the whole app. Everything else is `Scoped` -- one per request.

## How It All Connects in Program.cs

`Program.cs` just calls one method and the entire chain is wired up:

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddBusinessLogicsEF(connectionString);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUserFilter>();
```

See: `../../eCommmerce/Program.cs`

`AddBusinessLogicsEF` calls `AddDataAccessEF` internally, which registers the DbContext and repositories. One line in `Program.cs` wires up dozens of services.

## Constructor Injection in Practice

Here's how `ProductService` declares its dependencies:

```csharp
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    public ProductService(
        IUnitOfWork unitOfWork,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }
}
```

See: `../../eCommmerce.BusinessLogics.EF/Services/ProductService.cs`

The DI container sees the constructor, resolves `IUnitOfWork` to `UnitOfWork`, resolves `IValidator<CreateProductDto>` to `CreateProductValidator`, and passes them in. You never call `new` yourself.

## The Interface to Implementation Pattern

Every service follows the same pattern:

1. Define an interface: `IProductService`
2. Implement it: `ProductService`
3. Register the mapping: `services.AddScoped<IProductService, ProductService>()`
4. Inject the interface: `public MyController(IProductService productService)`

The consumer only knows about the interface. The container decides which implementation to provide. Want to swap the implementation? Change one line in the registration -- no other code changes needed.

---

[← Previous: Migrations & Data Seeding](./13-migrations-seeding.md) | [Back to Index](./README.md) | [Next: Service Layer Pattern →](./15-service-layer.md)

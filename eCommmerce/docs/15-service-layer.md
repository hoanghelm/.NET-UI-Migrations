# Topics 15: Service Layer Pattern

[← Previous: Dependency Injection](./14-dependency-injection.md) | [Back to Index](./README.md) | [Next: Workflow Pattern →](./16-workflow-pattern.md)

---

## Why Not Put Logic in Controllers?

Controllers should be thin. Their job is: receive request, call service, return response. If you put business logic in controllers, you end up with:

- Fat controllers that are hard to read
- Duplicated logic when multiple controllers need the same operation
- Business rules that can't be tested without spinning up an HTTP context

The service layer sits between controllers and repositories. Controllers handle HTTP concerns. Services handle business logic. Repositories handle data access.

```
Controller  →  Service  →  Repository  →  Database
(HTTP)         (Logic)     (Data)         (SQL)
```

## The ServiceResult Pattern

How do you tell a controller whether an operation succeeded or failed, and what data to return? This project uses `ServiceResult`:

```csharp
public class ServiceResult
{
    public bool IsSuccess { get; protected set; }
    public List<string> Errors { get; protected set; } = new();

    public static ServiceResult Success() => new() { IsSuccess = true };
    public static ServiceResult Failure(string error) => new() { IsSuccess = false, Errors = new List<string> { error } };
    public static ServiceResult Failure(IEnumerable<string> errors) => new() { IsSuccess = false, Errors = errors.ToList() };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private set; }

    public static ServiceResult<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public new static ServiceResult<T> Failure(string error) => new() { IsSuccess = false, Errors = new List<string> { error } };
}
```

See: `../../eCommmerce.BusinessLogics.EF/Common/ServiceResult.cs`

No exceptions for expected failures. No magic return codes. Just check `IsSuccess` and either use `Data` or display `Errors`. Clean and predictable.

## Service Interface

Every service starts with an interface that defines what operations are available:

```csharp
public interface IProductService
{
    Task<ServiceResult<PagedResultDto<ProductDto>>> GetAllAsync(ProductFilterDto filter);
    Task<ServiceResult<ProductDto>> GetByIdAsync(Guid id);
    Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ServiceResult<ProductDto>> UpdateAsync(UpdateProductDto dto);
    Task<ServiceResult> DeleteAsync(Guid id);
}
```

See: `../../eCommmerce.BusinessLogics.EF/Interfaces/IProductService.cs`

Notice the inputs are DTOs (Data Transfer Objects), not entities. The service translates between the two worlds.

## DTOs -- Data Transfer Objects

DTOs define exactly what data flows in and out. They keep your entities from leaking to the outside world.

Input DTO -- what the client sends:

```csharp
public class CreateProductDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public Guid? CategoryId { get; set; }
    // ...
}
```

See: `../../eCommmerce.BusinessLogics.EF/DTOs/Products/CreateProductDto.cs`

The entity has fields like `Id`, `CreatedAt`, navigation properties -- stuff the client shouldn't set. The DTO strips all that away.

## Mapping Between DTOs and Entities

Extension methods handle the conversion:

```csharp
public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Price = entity.Price,
        CategoryName = entity.Category?.Name,
        CreatedAt = entity.CreatedAt,
        // ...
    };

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        Name = dto.Name,
        Price = dto.Price,
        CategoryId = dto.CategoryId,
        // ...
    };
}
```

See: `../../eCommmerce.BusinessLogics.EF/Mapping/ProductMappingExtensions.cs`

Simple, explicit, no magic. You can see exactly what maps where.

## The Full Flow: Controller to Database

Here's how creating a product works end-to-end:

**Controller** receives the request and delegates:
```csharp
// Simplified - the actual API controller would look like:
var result = await _productService.CreateAsync(dto);
if (!result.IsSuccess) return BadRequest(result.Errors);
return Ok(result.Data);
```

**Service** validates, checks business rules, and coordinates:
```csharp
public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
{
    var validation = _createValidator.Validate(dto);
    if (!validation.IsSuccess)
        return ServiceResult<ProductDto>.Failure(validation.Errors);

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

The flow: validate DTO, check business rules (unique SKU), map to entity, save through Unit of Work, return DTO. Each step has a clear purpose. If any step fails, return a failure result with a helpful message.

## Why This Works Well

- **Controllers stay thin** -- they just call services and return results
- **Business logic is testable** -- inject a mock `IUnitOfWork` and test the service in isolation
- **Errors are explicit** -- `ServiceResult` makes success/failure obvious without try-catch
- **DTOs protect your entities** -- clients never see or manipulate database objects directly

---

[← Previous: Dependency Injection](./14-dependency-injection.md) | [Back to Index](./README.md) | [Next: Workflow Pattern →](./16-workflow-pattern.md)

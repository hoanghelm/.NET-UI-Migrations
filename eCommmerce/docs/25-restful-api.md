[← Previous: Topic 24](./24-audit-logging.md) | [Back to Index](./README.md) | [Next: Topic 26 →](./26-swagger-openapi.md)

# Topics 25: Building RESTful APIs

So far we have been building MVC controllers that return HTML views. Now we are going to build API controllers that return JSON. Same project, same business logic layer -- just a different way to expose the data.

## What is REST?

REST (Representational State Transfer) maps HTTP methods to operations on resources:

| HTTP Method | Purpose        | Example Route         | Status Code |
|-------------|----------------|-----------------------|-------------|
| GET         | Read           | `GET /api/products`   | 200 OK      |
| POST        | Create         | `POST /api/products`  | 200 / 201   |
| PUT         | Update         | `PUT /api/products/1` | 200 OK      |
| DELETE      | Remove         | `DELETE /api/products/1` | 200 OK   |

The idea is simple: URLs represent resources (products, orders, users), and HTTP methods represent what you want to do with them.

## A Standard API Response

Before building controllers, we need a consistent response format. Every API endpoint in our project returns the same shape:

See: `../../../eCommmerce.Common/Models/ApiResponse.cs`

```csharp
public class ApiResponse
{
    public bool Success { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse Ok() => new() { Success = true };
    public static ApiResponse Fail(params string[] errors) => new() { Success = false, Errors = errors.ToList() };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
    public PaginationMeta? Meta { get; set; }

    public static ApiResponse<T> Ok(T data, PaginationMeta? meta = null)
        => new() { Success = true, Data = data, Meta = meta };
}
```

This means every JSON response looks like `{ "success": true, "data": { ... } }` or `{ "success": false, "errors": ["..."] }`. The frontend always knows what to expect.

## The Base API Controller

See: `../Controllers/Api/BaseApiController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    protected Guid CurrentUserId => User.GetUserId() ?? Guid.Empty;

    protected IActionResult ToResponse(ServiceResult result)
    {
        if (result.IsSuccess)
            return Ok(ApiResponse.Ok());
        return BadRequest(ApiResponse.Fail(result.Errors.ToArray()));
    }

    protected IActionResult ToResponse<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
            return Ok(ApiResponse<T>.Ok(result.Data!));
        return BadRequest(ApiResponse<T>.Fail(result.Errors.ToArray()));
    }
}
```

Key things here:
- **`[ApiController]`** -- enables automatic model validation and binding
- **`ControllerBase`** not `Controller` -- no view support, just data
- **`ToResponse()`** -- converts a `ServiceResult` from the business layer into a consistent HTTP response

## A Real CRUD Controller

See: `../Controllers/Api/ProductsController.cs`

```csharp
[Route("api/products")]
public class ProductsController : BaseApiController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
        => ToResponse(await _productService.GetAllAsync(filter));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
        => ToResponse(await _productService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        => ToResponse(await _productService.CreateAsync(dto));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
    {
        dto.Id = id;
        return ToResponse(await _productService.UpdateAsync(dto));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Delete(Guid id)
        => ToResponse(await _productService.DeleteAsync(id));
}
```

Notice: GET endpoints are `[AllowAnonymous]` (anyone can browse products), but POST/PUT/DELETE require authorization.

## MVC Controllers vs API Controllers

| Aspect          | MVC Controller             | API Controller            |
|-----------------|----------------------------|---------------------------|
| Base class      | `Controller`               | `ControllerBase`          |
| Returns         | `View()`, `RedirectToAction()` | `Ok()`, `BadRequest()` |
| Content type    | HTML                       | JSON                      |
| Model binding   | Forms + query string       | JSON body + query string  |
| Route prefix    | `/{controller}/{action}`   | `/api/{resource}`         |

## JSON Serialization

In `Program.cs`, we configure camelCase for JSON output:

```csharp
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<CurrentUserFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
```

So C# `PropertyName` becomes JSON `propertyName`. This is what JavaScript expects.

## What We Have Built

The project has API controllers for all major resources:

- `ProductsController` -- product CRUD
- `CategoriesController` -- category management
- `CartController` -- shopping cart operations
- `OrdersController` -- order management
- `AuthController` -- login/register
- `UsersController` -- user management
- `ReportsController` -- dashboard data

All of them inherit from `BaseApiController` and use the same `ToResponse()` pattern.

---

[← Previous: Topic 24](./24-audit-logging.md) | [Back to Index](./README.md) | [Next: Topic 26 →](./26-swagger-openapi.md)

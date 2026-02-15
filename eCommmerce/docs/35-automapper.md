[← Previous: CSS Root Variables & Theming](./34-css-root-variables-theming.md) | [Back to Index](./README.md) | [Next: AI-Assisted Development →](./36-ai-assisted-development.md)

---

# Topics 35 — AutoMapper

When you work with layered architecture, you constantly need to convert between entities (database models) and DTOs (what the API or views use). Doing this manually works fine for small projects, but gets repetitive as your models grow.

---

## What We Do Now (Manual Mapping)

> See: `../../eCommmerce.BusinessLogics.EF/Mapping/ProductMappingExtensions.cs`

In this project, we use extension methods to map manually:

```csharp
public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        SKU = entity.SKU,
        Price = entity.Price,
        StockQuantity = entity.StockQuantity,
        CategoryId = entity.CategoryId,
        CategoryName = entity.Category?.Name,
        ImageUrl = entity.ImageUrl,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    public static Product ToEntity(this CreateProductDto dto) => new()
    {
        Name = dto.Name,
        Description = dto.Description,
        SKU = dto.SKU,
        Price = dto.Price,
        StockQuantity = dto.StockQuantity,
        CategoryId = dto.CategoryId,
        ImageUrl = dto.ImageUrl,
        IsActive = dto.IsActive
    };
}
```

This is clear and easy to debug. But we have similar mapping files for **every entity** — Product, Category, Order, Cart, User.

> See: `../../eCommmerce.BusinessLogics.EF/Mapping/` — there are 5 mapping extension files doing the same kind of work.

---

## What AutoMapper Does

AutoMapper automatically maps properties with matching names between two classes. Instead of writing the mapping manually, you define a profile.

### 1. Install the Package

```bash
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
```

### 2. Create a Mapping Profile

```csharp
using AutoMapper;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name));

        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
    }
}
```

All the properties with matching names (`Id`, `Name`, `Price`, etc.) get mapped automatically. You only write rules for the ones that differ (`CategoryName` comes from a navigation property).

### 3. Register in DI

```csharp
// In Program.cs or DependencyInjection.cs
builder.Services.AddAutoMapper(typeof(ProductProfile).Assembly);
```

### 4. Use in Services

```csharp
public class ProductService
{
    private readonly IMapper _mapper;

    public ProductService(IMapper mapper)
    {
        _mapper = mapper;
    }

    public ProductDto GetProduct(Product entity)
    {
        return _mapper.Map<ProductDto>(entity);
    }

    public Product CreateProduct(CreateProductDto dto)
    {
        return _mapper.Map<Product>(dto);
    }
}
```

---

## Before vs After

| Approach | Pros | Cons |
|----------|------|------|
| **Manual (this project)** | Easy to debug, explicit, no magic | Repetitive, more code to maintain |
| **AutoMapper** | Less boilerplate, convention-based | Harder to debug, hidden logic, can mask errors |

---

## Custom Mapping Rules

When property names do not match, use `ForMember`:

```csharp
CreateMap<Product, ProductDto>()
    .ForMember(dest => dest.CategoryName,
               opt => opt.MapFrom(src => src.Category.Name));
```

To ignore a property:

```csharp
CreateMap<UpdateProductDto, Product>()
    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
```

To use `ReverseMap()` for two-way mapping:

```csharp
CreateMap<Category, CategoryDto>().ReverseMap();
```

---

## When NOT to Use AutoMapper

- **Very simple models** — if you only have 3-4 fields, manual mapping is clearer
- **Complex logic during mapping** — if the mapping involves business rules, keep it explicit
- **Performance-critical paths** — AutoMapper uses reflection which is slower than hand-written code

The manual approach in this project is a valid choice. AutoMapper is worth considering when you have many models with lots of matching properties and the manual mapping files start piling up.

---

## Key Takeaway

AutoMapper reduces boilerplate when converting between similar objects. It works best for straightforward property-to-property mapping. For complex mappings that involve logic, manual extension methods (like we have in this project) give you more control and clarity.

---

[← Previous: CSS Root Variables & Theming](./34-css-root-variables-theming.md) | [Back to Index](./README.md) | [Next: AI-Assisted Development →](./36-ai-assisted-development.md)

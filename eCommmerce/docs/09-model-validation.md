# Topics 9: Model Binding & Validation

[← Previous: Partial Views & Reusable Components](./08-partial-views-components.md) | [Back to Index](./README.md) | [Next: Entity Framework Core & PostgreSQL →](./10-entity-framework-setup.md)

---

## How Model Binding Works

When a user submits a form or sends JSON to your API, ASP.NET Core automatically maps the incoming data to a C# object. This is called **model binding** -- you don't have to manually pull values out of the request.

```
Form POST data:              Becomes this C# object:
Name=Laptop                  dto.Name = "Laptop"
Price=1299.99                dto.Price = 1299.99
SKU=LAPTOP-PRO-15            dto.SKU = "LAPTOP-PRO-15"
```

The framework looks at the property names on your C# class and matches them to form fields, query strings, route parameters, or JSON keys. It just works.

## Data Annotations

Data annotations are attributes you put on DTO properties to declare validation rules. Here's the actual `RegisterDto` from this project:

```csharp
public class RegisterDto
{
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare("Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;
}
```

See: `../../eCommmerce.BusinessLogics.EF/DTOs/Users/RegisterDto.cs`

And the `CreateProductDto` uses `[Range]` for numeric constraints:

```csharp
[Required]
[Range(0, double.MaxValue)]
public decimal Price { get; set; }

[Required]
[Range(0, int.MaxValue)]
public int StockQuantity { get; set; }
```

See: `../../eCommmerce.BusinessLogics.EF/DTOs/Products/CreateProductDto.cs`

Common annotations you'll use:
- `[Required]` -- field cannot be null or empty
- `[StringLength(200)]` -- max length
- `[Range(0, 999)]` -- numeric min/max
- `[EmailAddress]` -- must look like an email
- `[Compare("Password")]` -- must match another field
- `[MinLength(6)]` -- minimum string length

## ModelState.IsValid in Controllers

When the request hits your controller action, ASP.NET Core has already validated the model against those annotations. You just check `ModelState.IsValid`:

```csharp
[HttpPost]
public async Task<IActionResult> Register(RegisterDto dto)
{
    if (!ModelState.IsValid) return View(dto);

    var result = await _authService.RegisterAsync(dto);
    if (!result.IsSuccess)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError("", error);
        return View(dto);
    }
    // ... success path
}
```

See: `../../eCommmerce/Areas/Storefront/Controllers/AuthController.cs`

Notice the pattern: if validation fails, return the same view with the DTO so the form re-renders with errors. If a service returns errors, add them to `ModelState` manually with `AddModelError`.

## Client-Side Validation

Nobody likes submitting a form only to wait for a server round-trip to see "this field is required." Client-side validation gives instant feedback.

ASP.NET Core uses `jquery-validation-unobtrusive` which reads your data annotations automatically. In the Razor view, you use `asp-validation-for` tag helpers:

```html
<div class="mb-3">
    <label asp-for="Email" class="form-label"></label>
    <input asp-for="Email" class="form-control" type="email" />
    <span asp-validation-for="Email" class="text-danger"></span>
</div>
```

See: `../../eCommmerce/Areas/Storefront/Views/Auth/Register.cshtml`

The `asp-for` generates the right `name`, `id`, and `data-val-*` attributes. The `asp-validation-for` tag renders error messages inline. The validation scripts read those `data-val` attributes and handle everything client-side before the form even submits.

For a summary of all errors at the top of the form:

```html
<div asp-validation-summary="All" class="text-danger mb-3"></div>
```

## Custom Validators

Data annotations cover the basics, but sometimes you need more complex rules. This project uses a custom validator pattern with an `IValidator<T>` interface:

```csharp
public interface IValidator<T>
{
    ServiceResult Validate(T model);
}
```

Here's the `CreateProductValidator` -- it does the same checks as annotations but with more control over error messages:

```csharp
public class CreateProductValidator : IValidator<CreateProductDto>
{
    public ServiceResult Validate(CreateProductDto model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.Name))
            errors.Add("Name is required.");
        else if (model.Name.Length > 200)
            errors.Add("Name must not exceed 200 characters.");

        if (model.Price < 0)
            errors.Add("Price must be greater than or equal to 0.");

        return errors.Count > 0
            ? ServiceResult.Failure(errors)
            : ServiceResult.Success();
    }
}
```

See: `../../eCommmerce.BusinessLogics.EF/Validators/CreateProductValidator.cs`

These validators are registered via DI and injected into services:

```csharp
services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
```

The service calls the validator before doing any database work -- fail fast, fail cheap.

## Two Layers of Validation

Think of it this way:
1. **Data annotations** -- basic shape validation (required, length, format). Runs automatically on model binding.
2. **Custom validators** -- business rules (is SKU unique? does category exist?). Runs in the service layer.

Both matter. Annotations catch obvious mistakes early. Custom validators catch the stuff that requires business context.

---

[← Previous: Partial Views & Reusable Components](./08-partial-views-components.md) | [Back to Index](./README.md) | [Next: Entity Framework Core & PostgreSQL →](./10-entity-framework-setup.md)

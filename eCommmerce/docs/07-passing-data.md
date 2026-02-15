# Topics 7: Passing Data to Views

[← Previous: Razor Views & Layouts](./06-razor-views-layouts.md) | [Back to Index](./README.md) | [Next: Partial Views & Components →](./08-partial-views-components.md)

---

There are four main ways to get data from a controller into a view. Each has its place.

## 1. ViewBag (Dynamic)

`ViewBag` is a dynamic object. You set properties on it in the controller, and read them in the view. No compile-time checking -- if you typo the property name, you won't know until runtime.

**Controller:**
```csharp
[Area("Storefront")]
public class HomeController : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = _cacheManager.GetCategories();
        var products = await _productService.GetAllAsync(new ProductFilterDto { PageSize = 8, IsActive = true });
        if (products.IsSuccess) ViewBag.FeaturedProducts = products.Data?.Items;
        return View();
    }
}
```

**View:**
```html
@{
    var products = ViewBag.FeaturedProducts as List<ProductDto>;
    var categories = ViewBag.Categories as IEnumerable<CategoryDto>;
}

@if (categories != null && categories.Any())
{
    @foreach (var cat in categories)
    {
        <h5>@cat.Name</h5>
    }
}
```

See: `../Areas/Storefront/Controllers/HomeController.cs` and `../Areas/Storefront/Views/Home/Index.cshtml`

## 2. ViewData (Dictionary)

`ViewData` is a dictionary (`ViewData["key"]`). You need to cast values when reading them. The layout uses this for the page title:

**Controller or View:**
```csharp
ViewData["Title"] = "Dashboard";
```

**Layout:**
```html
<title>@ViewData["Title"] - eCommerce</title>
```

See: `../Views/Shared/_Layout.cshtml` (line 9)

`ViewBag` is actually a wrapper around `ViewData` -- they share the same storage. `ViewBag.Title` and `ViewData["Title"]` point to the same value.

## 3. TempData (Survives One Redirect)

`TempData` persists data across a single redirect. Once you read it, it's gone. Perfect for success/error messages after form submissions.

The project's notification partial reads from `TempData`:

```html
@if (TempData["Success"] != null)
{
    <div class="alert alert-success alert-dismissible fade show" role="alert">
        <i class="bi bi-check-circle"></i> @TempData["Success"]
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}
@if (TempData["Error"] != null)
{
    <div class="alert alert-danger alert-dismissible fade show" role="alert">
        <i class="bi bi-exclamation-circle"></i> @TempData["Error"]
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    </div>
}
```

See: `../Views/Shared/_Notification.cshtml`

A controller would set it like this:
```csharp
TempData["Success"] = "Product created successfully!";
return RedirectToAction("Index");
```

The redirect happens, the Index view renders, `_Notification` reads `TempData["Success"]`, shows the alert, and the data is gone.

## 4. Strongly-Typed Models

The most robust approach. You pass a model object to `View()` and declare it in the view with `@model`:

**Controller:**
```csharp
public async Task<IActionResult> Details(Guid id)
{
    var result = await _productService.GetByIdAsync(id);
    if (!result.IsSuccess) return NotFound();
    return View(result.Data);  // Pass ProductDto to the view
}
```

**View:**
```html
@model ProductDto

<h1>@Model.Name</h1>
<p>$@Model.Price.ToString("N2")</p>
<p>@Model.CategoryName</p>
```

See: `../Areas/Storefront/Controllers/ProductController.cs`

You get full IntelliSense and compile-time checking. If `ProductDto` doesn't have a `Name` property, you'll know immediately.

## ViewBag Injection Pattern (Filters)

This project uses an action filter to inject the current user into `ViewBag` for every request:

```csharp
public class CurrentUserFilter : IAsyncActionFilter
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAuthService _authService;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (_currentUser.IsAuthenticated && _currentUser.UserId.HasValue)
        {
            var result = await _authService.GetCurrentUserAsync(_currentUser.UserId.Value);
            if (result.IsSuccess && context.Controller is Controller controller)
            {
                controller.ViewBag.CurrentUser = result.Data;
            }
        }
        await next();
    }
}
```

See: `../Filters/CurrentUserFilter.cs`

This runs before every controller action. The layouts then use `ViewBag.CurrentUser` to show the user's name, role, and conditional navigation links.

## When to Use Which

| Approach | Use When |
|----------|----------|
| **ViewBag** | Quick, ad-hoc data (categories dropdown, flags) |
| **ViewData** | String-keyed data, especially page titles |
| **TempData** | Flash messages after redirects |
| **@model** | Primary view data -- always prefer this for the main content |

Rule of thumb: if the data is the main purpose of the view, use `@model`. If it's supplementary, `ViewBag` is fine.

---

[← Previous: Razor Views & Layouts](./06-razor-views-layouts.md) | [Back to Index](./README.md) | [Next: Partial Views & Components →](./08-partial-views-components.md)

# Topics 5: Controllers & Routing

[← Previous: Request Pipeline](./04-request-pipeline.md) | [Back to Index](./README.md) | [Next: Razor Views & Layouts →](./06-razor-views-layouts.md)

---

## What Controllers Do

Controllers are the traffic cops of your app. They receive HTTP requests, do some work (usually by calling a service), and return a response.

Every controller inherits from `Controller` (for views) or `ControllerBase` (for APIs).

## Convention-Based Routing

In `Program.cs`, we define route templates:

```csharp
// Area route -- matches /Backoffice/Dashboard/Index
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Default route -- matches /Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

The `{controller=Home}` means "use HomeController if none specified." The `{id?}` means "id is optional."

So a URL like `/storefront/product/details/abc123` maps to:
- Area: `Storefront`
- Controller: `ProductController`
- Action: `Details`
- id: `abc123`

See: `../Program.cs` (lines 102-108)

## How Areas Work

Areas let you organize your app into sections. This project has two: **Storefront** and **Backoffice**.

A controller declares its area with the `[Area]` attribute:

```csharp
[Area("Storefront")]
[AllowAnonymous]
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

See: `../Areas/Storefront/Controllers/HomeController.cs`

And the Backoffice area uses authorization:

```csharp
[Area("Backoffice")]
[Authorize(Roles = "Manager,Warehouse,Admin")]
public class DashboardController : Controller
{
    public IActionResult Index() => View();
}
```

See: `../Areas/Backoffice/Controllers/DashboardController.cs`

Notice the difference -- Storefront uses `[AllowAnonymous]` (anyone can browse), while Backoffice uses `[Authorize(Roles = "...")]` (staff only).

## The Root HomeController

There's a clever controller at the root level that acts as a router:

```csharp
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Index", "Home", new { area = "Storefront" });

        var role = User.GetRole();

        return role switch
        {
            "Admin" or "Manager" or "Warehouse" => RedirectToAction("Index", "Dashboard", new { area = "Backoffice" }),
            _ => RedirectToAction("Index", "Home", new { area = "Storefront" })
        };
    }
}
```

Hit the root URL `/` and this controller decides where to send you based on your role. Not authenticated? Go to Storefront. Admin? Go to Backoffice.

See: `../Controllers/HomeController.cs`

## Common Action Results

Controllers return `IActionResult`. Here are the ones you'll use most:

| Method | What It Does | HTTP Status |
|--------|-------------|-------------|
| `View()` | Renders a Razor view | 200 |
| `View(model)` | Renders view with data | 200 |
| `RedirectToAction("Index", "Home")` | Redirects to another action | 302 |
| `Json(data)` | Returns JSON | 200 |
| `Ok(data)` | Returns JSON with 200 | 200 |
| `NotFound()` | Returns 404 | 404 |

Real example from the project:

```csharp
public async Task<IActionResult> Details(Guid id)
{
    var result = await _productService.GetByIdAsync(id);
    if (!result.IsSuccess) return NotFound();
    return View(result.Data);
}
```

See: `../Areas/Storefront/Controllers/ProductController.cs`

## Attribute Routing (for APIs)

Besides convention-based routing, you can use attributes directly on actions. This project uses convention-based for MVC views and attribute routing for API endpoints. You'll typically see `[Route("api/...")]` and `[HttpGet]`, `[HttpPost]`, etc. on API controllers.

---

[← Previous: Request Pipeline](./04-request-pipeline.md) | [Back to Index](./README.md) | [Next: Razor Views & Layouts →](./06-razor-views-layouts.md)

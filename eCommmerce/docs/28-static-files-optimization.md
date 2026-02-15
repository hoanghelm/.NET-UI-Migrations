[← Previous: Topic 27](./27-frontend-javascript-architecture.md) | [Back to Index](./README.md) | [Next: Topic 29 →](./29-caching-strategy.md)

# Topics 28: Static Files & Cache Busting

Static files are the CSS, JavaScript, images, and libraries that the browser downloads. Getting them served correctly -- and cached efficiently -- matters for performance.

## Serving Static Files

In .NET Core, static files live in `wwwroot/`. The middleware to serve them is in `Program.cs`:

See: `../Program.cs`

```csharp
var cacheMaxAge = app.Configuration.GetValue<int>("App:StaticFileCache:MaxAgeSeconds", 604800);
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = $"public, max-age={cacheMaxAge}";
    }
});
```

This tells browsers to cache static files. The `MaxAgeSeconds` is configurable -- 604800 seconds (7 days) in development, 2592000 (30 days) in production.

From `appsettings.Production.json`:
```json
"StaticFileCache": {
    "MaxAgeSeconds": 2592000
}
```

## Cache Busting with asp-append-version

Caching is great until you deploy new CSS or JS and users still see the old version. The fix is `asp-append-version="true"`.

See: `../Views/Shared/_Layout.cshtml`

```html
<link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
<script src="~/js/notification.js" asp-append-version="true"></script>
<script src="~/js/api-config.js" asp-append-version="true"></script>
```

What this does: at runtime, .NET computes a hash of the file contents and appends it as a query string:

```html
<link rel="stylesheet" href="/css/site.css?v=abc123def456" />
```

When the file changes, the hash changes, the URL changes, and the browser fetches the new version. When the file has not changed, the URL stays the same and the browser uses its cache. You get the best of both worlds.

## wwwroot Organization

Our project organizes static files like this:

```
wwwroot/
  css/
    site.css              <- global styles and CSS variables
    storefront.css        <- storefront-specific styles
  js/
    api-config.js         <- fetch wrapper
    notification.js       <- toast system
    site.js               <- general utilities
    services/
      product-service.js  <- API service modules
      cart-service.js
      order-service.js
      category-service.js
      dashboard-service.js
  lib/                    <- third-party libraries (if any)
```

## CSS Custom Properties for Theming

See: `../wwwroot/css/site.css`

```css
:root {
    --primary-color: #3f51b5;
    --primary-dark: #303f9f;
    --primary-light: #c5cae9;
    --success: #4caf50;
    --warning: #ff9800;
    --error: #f44336;
    --text-primary: #212121;
    --text-secondary: #757575;
    --background: #f5f5f5;
    --surface: #ffffff;
    --border-color: #e0e0e0;
    --spacing-sm: 8px;
    --spacing-md: 16px;
    --spacing-lg: 24px;
    --shadow-sm: 0 1px 3px rgba(0,0,0,0.12);
    --shadow-md: 0 4px 6px rgba(0,0,0,0.1);
}
```

All colors, spacing, and shadows are defined as CSS custom properties. To change the theme, you modify these variables in one place. The rest of the CSS references them:

```css
.btn-primary { background: var(--primary-color); border-color: var(--primary-color); }
.card { border-radius: var(--border-radius-md); box-shadow: var(--shadow-sm); }
```

## The Middleware Order Matters

`UseStaticFiles()` comes before `UseRouting()` in the pipeline. This means static file requests are handled early -- they never hit routing, authentication, or controller logic. This is intentional and efficient.

```csharp
app.UseStaticFiles(...);   // Static files first
app.UseCors(...);
app.UseRouting();          // Then routing
app.UseAuthentication();   // Then auth
app.UseAuthorization();
```

---

[← Previous: Topic 27](./27-frontend-javascript-architecture.md) | [Back to Index](./README.md) | [Next: Topic 29 →](./29-caching-strategy.md)

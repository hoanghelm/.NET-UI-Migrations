# Topics 6: Razor Views & Layouts

[← Previous: Controllers & Routing](./05-controllers-routing.md) | [Back to Index](./README.md) | [Next: Passing Data to Views →](./07-passing-data.md)

---

## What is Razor?

Razor is a syntax for mixing C# with HTML. Any time you see `@` in a `.cshtml` file, that's Razor switching from HTML to C#.

```html
<h1>Welcome, @User.Identity.Name</h1>

@if (products.Any())
{
    <ul>
        @foreach (var p in products)
        {
            <li>@p.Name - $@p.Price.ToString("N2")</li>
        }
    </ul>
}
```

The rule is simple: `@` starts C# code. Razor is smart enough to figure out where C# ends and HTML begins.

## Layouts: The Shared Shell

Layouts are like master templates. They define the common HTML structure (navbar, footer, scripts), and individual views fill in the unique content.

This project has two layouts:

### Storefront Layout (`_Layout.cshtml`)

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <title>@ViewData["Title"] - eCommerce</title>
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    @await RenderSectionAsync("Styles", required: false)
</head>
<body>
    <nav class="navbar navbar-expand-lg navbar-dark sticky-top">
        <!-- Storefront navigation: Products, Cart, Orders, Login -->
    </nav>

    <main>
        @RenderBody()    <!-- YOUR VIEW CONTENT GOES HERE -->
    </main>

    <footer><!-- ... --></footer>

    <script src="~/js/notification.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

See: `../Views/Shared/_Layout.cshtml`

### Backoffice Layout (`_BackofficeLayout.cshtml`)

```html
<body>
    <nav><!-- Backoffice top nav --></nav>

    <div class="backoffice-wrapper">
        <aside class="sidebar">
            <!-- Sidebar: Dashboard, Products, Categories, Orders, Users, Reports -->
        </aside>
        <div class="backoffice-content">
            @RenderBody()
        </div>
    </div>
</body>
```

See: `../Views/Shared/_BackofficeLayout.cshtml`

The Storefront has a simple navbar layout. The Backoffice has a sidebar navigation layout. Same app, different shells.

## _ViewStart.cshtml: Setting the Default Layout

Instead of specifying the layout in every single view, `_ViewStart.cshtml` sets a default:

```csharp
@{
    Layout = "_Layout";
}
```

See: `../Views/_ViewStart.cshtml`

Each area can override this. The Backoffice area has its own `_ViewStart.cshtml`:

```csharp
@{
    Layout = "~/Views/Shared/_BackofficeLayout.cshtml";
}
```

See: `../Areas/Backoffice/Views/_ViewStart.cshtml`

So all Storefront views automatically use `_Layout`, and all Backoffice views use `_BackofficeLayout`. No repetition.

## _ViewImports.cshtml: Global Usings

This file adds `@using` directives and tag helpers that apply to all views:

```csharp
@using eCommmerce
@using eCommmerce.BusinessLogics.EF.DTOs.Auth
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

See: `../Views/_ViewImports.cshtml`

Without `@addTagHelper`, you can't use tag helpers like `asp-controller`, `asp-action`, `asp-append-version`, etc.

## Key Razor Concepts

### @RenderBody()

Every layout must call `@RenderBody()` exactly once. This is where the child view's content gets inserted.

### @RenderSection / @section

Layouts can define named sections for optional content:

```html
<!-- In the layout -->
@await RenderSectionAsync("Scripts", required: false)
```

Views can then fill those sections:

```html
<!-- In a view -->
@section Scripts {
    <script src="~/js/services/dashboard-service.js"></script>
}
```

The `required: false` means it's optional -- views don't have to define it.

See: `../Areas/Backoffice/Views/Dashboard/Index.cshtml` for a real example of `@section Scripts`

### Common Razor Syntax

```html
@* This is a Razor comment *@

@{ var title = "Hello"; }          <!-- Code block -->

<h1>@title</h1>                    <!-- Output variable -->

<p>@DateTime.Now.Year</p>          <!-- Inline expression -->

@if (condition) { }                <!-- Conditionals -->
@foreach (var item in list) { }    <!-- Loops -->

@model ProductDto                  <!-- Strongly-typed model -->
@Model.Name                        <!-- Access model property -->
```

---

[← Previous: Controllers & Routing](./05-controllers-routing.md) | [Back to Index](./README.md) | [Next: Passing Data to Views →](./07-passing-data.md)

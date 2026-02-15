[← Previous: AutoMapper](./35-automapper.md) | [Back to Index](./README.md)

---

# Topics 36 — AI-Assisted Development with GitHub Copilot in Visual Studio

Writing code is one thing — writing it faster while keeping quality is another. GitHub Copilot integrates directly into Visual Studio and can help you scaffold, debug, and refactor .NET Core MVC code significantly faster.

---

## Setting Up Copilot in Visual Studio

1. Open Visual Studio 2022 (17.8 or later)
2. Go to **Extensions → Manage Extensions**
3. Search for **GitHub Copilot** and install it
4. Sign in with your GitHub account (requires Copilot subscription)
5. You should see the Copilot icon in the bottom status bar

---

## Core Features

### Code Completion (Tab to Accept)

As you type, Copilot suggests the next lines in grey text. Press **Tab** to accept.

For example, start typing a new action method in a controller:

```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetById(int id)
{
    // Copilot will suggest the full method body based on your service pattern
```

It picks up on patterns from your project — if your other methods use `_productService` and return `ToResponse()`, it will suggest the same pattern.

### Inline Chat (Ctrl+I)

Select a block of code and press **Ctrl+I** to ask Copilot to modify it. Examples:

- Select a controller action → "Add validation for null input"
- Select a method → "Convert this to async"
- Select a CSS block → "Add responsive breakpoints"

### Copilot Chat Panel

Open with **View → GitHub Copilot Chat** or **Ctrl+Shift+I**. This is for longer conversations:

- "Explain how the order workflow works in this solution"
- "What would break if I change OrderStatus enum?"
- "Help me write a unit test for ProductService.CreateAsync"

---

## Slash Commands in Chat

Copilot Chat supports special commands:

| Command | What It Does |
|---------|-------------|
| `/explain` | Explains selected code in plain language |
| `/fix` | Suggests a fix for errors or warnings |
| `/tests` | Generates unit tests for selected code |
| `/doc` | Adds XML documentation comments |
| `/optimize` | Suggests performance improvements |

### Example: Generate Tests

Select `ProductService.CreateAsync`, type `/tests` in Copilot Chat, and it will generate xUnit or NUnit tests covering happy path and edge cases based on your actual code.

---

## Agent Mode (@workspace)

This is where Copilot gets really powerful. Using `@workspace` gives Copilot context of your **entire solution** — not just the current file.

### Examples for .NET MVC Projects

**"@workspace add a new API endpoint for exporting orders as CSV"**
- Copilot will look at your existing API controllers, service layer, and suggest changes across multiple files: controller, service interface, service implementation, DTO if needed.

**"@workspace explain the authentication flow"**
- It will find `CookieAuthenticationSetup.cs`, `AuthController.cs`, `PermissionHandler.cs` and explain how they connect.

**"@workspace create a new entity called Supplier with name, email, phone, and set up the repository"**
- It looks at your existing entities, configurations, repositories, and generates code following the same patterns.

---

## Practical Tips for This Project

### Scaffolding Following Existing Patterns

Copilot learns from your codebase. Since this project has consistent patterns, it works really well:

| Task | What to Ask |
|------|------------|
| New entity | "Create a Supplier entity following the same pattern as Product" |
| New repository | "Add ISupplierRepository and SupplierRepository like IProductRepository" |
| New service | "Create SupplierService with CRUD following ProductService pattern" |
| New API controller | "Add SuppliersController following ProductsController pattern" |
| New DTO | "Create SupplierDto and CreateSupplierDto following ProductDto" |
| EF configuration | "Create SupplierConfiguration following ProductConfiguration" |
| Mapping | "Add SupplierMappingExtensions following ProductMappingExtensions" |

Because the project follows consistent naming and structure, Copilot picks up on it and generates code that fits right in.

### Reviewing Code for Issues

Ask Copilot to review:
- "Review this controller for security issues"
- "Check if this service handles all edge cases"
- "Are there any SQL injection risks in this query?"

### Writing Razor Views

Copilot can help with Razor too:
- "Create a table view for suppliers using the same style as ProductManagement/Index.cshtml"
- "Add a form for editing supplier details following the product edit form pattern"

---

## Copilot with CSS and JavaScript

It is not just for C#. In this project:

- **CSS**: "Add a hover effect to .product-card that scales up slightly" — it will reference your existing variables like `var(--shadow-lg)`
- **JavaScript**: "Create a supplier-service.js following the pattern in product-service.js" — it will use your `ApiConfig` fetch wrapper

---

## Tips for Getting Better Results

1. **Be specific** — "Add null check for product" works better than "improve this code"
2. **Reference existing files** — "Follow the pattern in ProductService" helps Copilot match your style
3. **Review everything** — Copilot suggests, you decide. Always read before accepting
4. **Use @workspace for multi-file changes** — single file context misses dependencies
5. **Well-structured code helps** — projects like this one with clear patterns get better suggestions because Copilot has good examples to learn from

---

## Key Takeaway

Copilot is a productivity tool, not a replacement for understanding the code. It works best when your project already has good patterns (like this one does) because it can replicate them consistently. Use it to reduce boilerplate, scaffold new features, and catch issues — but always review what it generates.

---

You have completed all topics! Go back to the [Course Index](./README.md) to review any topic you want to revisit.

---

[← Previous: AutoMapper](./35-automapper.md) | [Back to Index](./README.md)

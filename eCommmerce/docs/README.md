# .NET Core MVC — From Scratch to Production

> This documentation walks through building a real eCommerce application with ASP.NET Core MVC. Each topic covers a specific concept with references to the actual code in this project so you can see how everything connects together.

---

## What We Are Building

An eCommerce system that has two sides:

- **Storefront** — where customers browse products, add to cart, and submit purchase requests
- **Backoffice** — where Warehouse Officers verify orders and Managers approve them
- **REST API** — JSON endpoints that power the frontend and expose public webhooks
- **Order Workflow** — a simple flow: Pending → Verified → Approved → Completed

**Tech stack:** ASP.NET Core 8.0, PostgreSQL, Entity Framework Core, Bootstrap 5, jQuery, Vanilla JavaScript

---

## Topics

### Module 1: Foundation

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 01 | [Introduction to .NET Core MVC](./01-introduction.md) | What .NET Core MVC is and why we use it |
| 02 | [Setting Up Your Project](./02-setting-up-project.md) | Creating the solution in Visual Studio, project references, first run |
| 03 | [Project Structure & Best Practices](./03-project-structure.md) | How to organize folders, what each layer does, naming conventions |
| 04 | [The Request Pipeline](./04-request-pipeline.md) | What happens from browser click to server response — the full flow |

### Module 2: MVC Core Concepts

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 05 | [Controllers & Routing](./05-controllers-routing.md) | How URLs map to code, route templates, areas, action results |
| 06 | [Razor Views & Layouts](./06-razor-views-layouts.md) | Razor syntax, shared layouts, sections, `_ViewStart` and `_ViewImports` |
| 07 | [Passing Data to Views](./07-passing-data.md) | ViewBag, ViewData, TempData, and strongly-typed models |
| 08 | [Partial Views & Reusable Components](./08-partial-views-components.md) | Breaking views into reusable pieces |
| 09 | [Model Binding & Validation](./09-model-validation.md) | Data annotations, form validation, `ModelState` |

### Module 3: Data Access Layer

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 10 | [Entity Framework Core & PostgreSQL](./10-entity-framework-setup.md) | Setting up DbContext, entities, connection to PostgreSQL |
| 11 | [Repository Pattern](./11-repository-pattern.md) | Abstracting data access with generic and specialized repositories |
| 12 | [Unit of Work](./12-unit-of-work.md) | Managing transactions across multiple repositories |
| 13 | [Migrations & Data Seeding](./13-migrations-seeding.md) | Database versioning and populating initial data |

### Module 4: Business Logic Layer

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 14 | [Dependency Injection](./14-dependency-injection.md) | Registering services, lifetimes, constructor injection |
| 15 | [Service Layer Pattern](./15-service-layer.md) | ServiceResult, DTOs, keeping controllers thin |
| 16 | [Workflow Pattern](./16-workflow-pattern.md) | Designing the order processing flow so it is easy to extend |

### Module 5: Security

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 17 | [Authentication with Cookies](./17-authentication-cookies.md) | Cookie scheme, claims, sign-in/sign-out |
| 18 | [Authorization — Roles & Policies](./18-authorization-roles-policies.md) | `[Authorize]`, role-based access, permission-based policies |
| 19 | [CORS Security](./19-cors-security.md) | Controlling which origins can call your API |
| 20 | [API Key Authentication](./20-api-key-authentication.md) | Protecting public APIs with key validation |

### Module 6: Middleware & Pipeline

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 21 | [Middleware Fundamentals](./21-middleware-fundamentals.md) | Writing custom middleware, execution order, short-circuiting |
| 22 | [Rate Limiting](./22-rate-limiting.md) | Throttling requests per IP address |
| 23 | [Audit Logging](./23-audit-logging.md) | Capturing request info, IP address, user tracking |
| 24 | [Global Exception Handling](./24-exception-handling.md) | Catching errors globally, custom exceptions, API vs MVC responses |

### Module 7: API & Frontend

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 25 | [Building RESTful APIs](./25-restful-api.md) | API controllers, JSON responses, `ApiResponse<T>` |
| 26 | [Swagger & OpenAPI](./26-swagger-openapi.md) | Auto-generated API documentation |
| 27 | [Frontend JavaScript Architecture](./27-frontend-javascript-architecture.md) | Service layer in JS, fetch wrapper, notification system |
| 28 | [Static Files & Cache Busting](./28-static-files-optimization.md) | `asp-append-version`, cache headers, organizing wwwroot |

### Module 8: Advanced

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 29 | [Caching Strategy](./29-caching-strategy.md) | In-memory cache, CacheManager, auto-refresh for master data |
| 30 | [Current User Injection](./30-current-user-injection.md) | Action filters, getting current user info anywhere |
| 31 | [Email Notifications](./31-email-notifications.md) | Sending emails on order workflow events |
| 32 | [Configuration Management](./32-configuration-management.md) | Per-environment settings, feature flags, options pattern |
| 33 | [Logging Best Practices](./33-logging-best-practices.md) | What to log, log levels, structured logging |

### Module 9: Bonus

| # | Topics | What You Will Learn |
|---|--------|---------------------|
| 34 | [CSS Root Variables & Theming](./34-css-root-variables-theming.md) | Design system with CSS variables, Bootstrap overrides, dark mode approach |
| 35 | [AutoMapper](./35-automapper.md) | Automatic object mapping vs manual mapping, when to use each |
| 36 | [AI-Assisted Development with GitHub Copilot](./36-ai-assisted-development.md) | Using Copilot in Visual Studio to speed up .NET MVC development |

---

## Project Structure

| Project | What It Does |
|---------|-------------|
| `eCommmerce` | The web app — controllers, views, middleware, static files |
| `eCommmerce.BusinessLogics.EF` | Services, DTOs, validators, workflow logic |
| `eCommmerce.DataAccess.EF` | DbContext, entities, repositories, migrations |
| `eCommmerce.Common` | Shared stuff — constants, enums, extensions, helpers |

## Before You Start

You will need:
- Visual Studio 2022+ (or VS Code with C# extension)
- .NET 8.0 SDK
- PostgreSQL
- Basic knowledge of C#, HTML, CSS, and JavaScript

---

> **Start here:** [Topics 01 — Introduction to .NET Core MVC](./01-introduction.md)

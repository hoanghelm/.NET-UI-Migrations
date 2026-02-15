# Topics 3: Project Structure & Best Practices

[← Previous: Setting Up](./02-setting-up-project.md) | [Back to Index](./README.md) | [Next: Request Pipeline →](./04-request-pipeline.md)

---

## The Big Picture

```
eCommmerce/                          ← Web application (UI + API)
eCommmerce.BusinessLogics.EF/        ← Business logic layer
eCommmerce.DataAccess.EF/            ← Data access layer
eCommmerce.Common/                   ← Shared utilities
```

Let's walk through each one.

## eCommmerce (Web Project)

```
eCommmerce/
├── Areas/
│   ├── Backoffice/              ← Admin panel (dashboard, product/order/user management)
│   │   ├── Controllers/         ← DashboardController, ProductManagementController, etc.
│   │   └── Views/               ← Razor views for each controller
│   └── Storefront/              ← Customer-facing (home, products, cart, orders)
│       ├── Controllers/         ← HomeController, ProductController, CartController, etc.
│       └── Views/               ← Razor views for each controller
├── Auth/                        ← Cookie auth setup, policy definitions, permission handler
├── Controllers/                 ← Root-level controllers (HomeController for routing)
├── Filters/                     ← Action filters (CurrentUserFilter)
├── Infrastructure/              ← MigrationManager for auto-running EF migrations
├── Middleware/                  ← Global exception handler, rate limiting, audit logging, API key auth
├── Views/
│   └── Shared/                  ← Layouts, partial views (_Layout, _BackofficeLayout, _Notification)
├── wwwroot/                     ← Static files (css/, js/, images/)
└── Program.cs                   ← Application entry point
```

See: `../Controllers/HomeController.cs`, `../Middleware/`, `../Areas/`

## eCommmerce.DataAccess.EF

```
eCommmerce.DataAccess.EF/
├── Configurations/              ← EF Core entity configurations (fluent API)
│   ├── ProductConfiguration.cs
│   ├── CategoryConfiguration.cs
│   ├── UserConfiguration.cs
│   └── ... (13 config files total)
├── Data/
│   └── AppDbContext.cs          ← The EF Core DbContext
├── Entities/                    ← Domain entities (Product, User, Cart, Order, etc.)
│   └── BaseEntity.cs           ← Common fields: Id, CreatedAt, UpdatedAt
├── Interfaces/                  ← Repository interfaces
├── Migrations/                  ← EF Core migration files
├── Repositories/                ← Repository implementations
│   ├── Repository.cs            ← Generic base repository
│   ├── UnitOfWork.cs            ← Coordinates multiple repos in one transaction
│   └── ProductRepository.cs, CartRepository.cs, etc.
├── Seeders/                     ← DataSeeder for initial data
└── DependencyInjection.cs       ← Extension method to register all DA services
```

## eCommmerce.BusinessLogics.EF

```
eCommmerce.BusinessLogics.EF/
├── Common/
│   └── ServiceResult.cs         ← Generic result wrapper (success/fail + data + errors)
├── DTOs/                        ← Data Transfer Objects organized by domain
│   ├── Products/                ← ProductDto, CreateProductDto, ProductFilterDto
│   ├── Categories/, Orders/, Users/, Cart/, Auth/, etc.
│   └── Reports/, ApiKeys/
├── Interfaces/                  ← Service interfaces (IProductService, IOrderService, etc.)
├── Mapping/                     ← Extension methods to map Entity ↔ DTO
├── Services/                    ← Service implementations
│   ├── ProductService.cs, OrderService.cs, AuthService.cs, etc.
│   └── CacheManager.cs          ← In-memory caching for categories
├── Validators/                  ← Input validation (CreateProductValidator, RegisterValidator)
├── Workflow/                    ← Order status workflow (state machine pattern)
│   ├── IWorkflowStep.cs
│   ├── OrderStatusTransitionMap.cs
│   └── Steps/                   ← Individual workflow step implementations
└── DependencyInjection.cs       ← Extension method to register all BL services
```

## eCommmerce.Common

```
eCommmerce.Common/
├── Constants/                   ← AppConstants, CacheKeys, PolicyNames
├── Enums/                       ← OrderStatus, PermissionCode, RoleType
├── Exceptions/                  ← AppException, NotFoundException, ForbiddenException, etc.
├── Extensions/                  ← ClaimsPrincipalExtensions, QueryableExtensions, StringExtensions
├── Helpers/                     ← PasswordHasher, ApiKeyGenerator
└── Models/                      ← ApiResponse<T>, PaginationMeta
```

## Why Separate Projects?

The dependency rule is simple:

```
Web → BusinessLogics → DataAccess → Common
 └─────────────────────────────────→ Common
```

This means:
- **Views never talk to the database directly** -- they go through Controllers → Services → Repositories
- **Business logic doesn't know about HTTP** -- it works with DTOs, not HttpContext
- **Data access doesn't know about business rules** -- it just reads/writes entities
- **Common has zero dependencies** -- pure utilities anyone can use

If you put everything in one project, changing the database would mean rewriting half your app. With this structure, you swap out `DataAccess.EF` and nothing else changes.

---

[← Previous: Setting Up](./02-setting-up-project.md) | [Back to Index](./README.md) | [Next: Request Pipeline →](./04-request-pipeline.md)

# Topics 1: Introduction to .NET Core MVC

| [Back to Index](./README.md) | [Next: Setting Up Your Project →](./02-setting-up-project.md) |

---

## What is ASP.NET Core?

ASP.NET Core is Microsoft's open-source, cross-platform framework for building web applications. It runs on Windows, Linux, and macOS. It's fast, modular, and designed for modern web development.

Key points:
- **Open-source** -- community-driven, hosted on GitHub
- **Cross-platform** -- deploy on any OS
- **High performance** -- one of the fastest web frameworks in benchmarks
- **Built-in dependency injection** -- no third-party container needed

## The MVC Pattern

MVC stands for **Model-View-Controller**. It's a way to organize your code so that different concerns don't bleed into each other.

```
┌─────────────────────────────────────────────┐
│                  Browser                    │
│            (sends HTTP request)             │
└──────────────────┬──────────────────────────┘
                   │
                   ▼
┌──────────────────────────────────────────────┐
│              Controller                      │
│   - Receives request                         │
│   - Calls service/model layer                │
│   - Picks which View to return               │
└──────┬───────────────────────┬───────────────┘
       │                       │
       ▼                       ▼
┌──────────────┐      ┌───────────────┐
│    Model     │      │     View      │
│  (data +     │      │  (HTML +      │
│   business   │      │   Razor       │
│   logic)     │      │   template)   │
└──────────────┘      └───────────────┘
```

- **Model** -- Represents data and business rules
- **View** -- Renders the UI (HTML) using Razor templates
- **Controller** -- Handles incoming requests, coordinates between Model and View

## Why MVC Matters

Without MVC, you'd end up with HTML mixed with database queries mixed with business logic -- all in one file. That's a nightmare to maintain.

MVC gives you **separation of concerns**:
- Change the UI without touching business logic
- Swap databases without rewriting controllers
- Test each layer independently

## What This Project Demonstrates

This eCommerce application has two main areas:

- **Storefront** -- Customer-facing: browse products, manage cart, place orders
- **Backoffice** -- Admin panel: manage products, categories, orders, users

See: `../Areas/Storefront/Controllers/` and `../Areas/Backoffice/Controllers/`

## Layered Architecture

The project is split into 4 separate projects, each with a clear responsibility:

```
eCommmerce                  → Web app (Controllers, Views, Middleware)
eCommmerce.BusinessLogics.EF → Services, DTOs, Validators, Workflow
eCommmerce.DataAccess.EF     → Entities, Repositories, EF Configurations
eCommmerce.Common            → Constants, Enums, Exceptions, Helpers
```

This isn't random -- there's a rule: **dependencies only flow downward**. The web project knows about BusinessLogics, BusinessLogics knows about DataAccess, and everyone can use Common. Never the other way around.

We'll dig deeper into this structure in Topics 3.

---

| [Back to Index](./README.md) | [Next: Setting Up Your Project →](./02-setting-up-project.md) |

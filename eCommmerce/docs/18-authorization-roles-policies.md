# Topics 18: Authorization -- Roles & Policies

[<- Previous: Authentication with Cookies](./17-authentication-cookies.md) | [Back to Index](./README.md) | [Next: CORS Security ->](./19-cors-security.md)

---

## Roles vs Policies

Authentication answers "who are you?" -- authorization answers "what can you do?"

.NET Core gives you two approaches:

- **Role-based**: Simple. Check if user belongs to a group.
- **Policy-based**: Flexible. Check any condition you want (permissions, claims, custom logic).

## Role-Based Authorization

The quick and dirty approach. Just slap `[Authorize]` with roles:

```csharp
[Authorize(Roles = "Admin,Manager")]
public class DashboardController : Controller { }
```

This works, but it gets messy fast. What happens when you add a new role that should also see the dashboard? You have to find and update every `[Authorize(Roles = ...)]` attribute across the whole codebase.

## Policy-Based Authorization (Better)

Instead of scattering role names everywhere, define named policies that map to specific permissions. This is what our project uses.

See: `../Auth/PolicySetup.cs`

```csharp
public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
{
    services.AddAuthorization(options =>
    {
        options.AddPolicy(PolicyNames.CanManageProducts, policy =>
            policy.Requirements.Add(new PermissionRequirement(PermissionCode.ProductCreate)));

        options.AddPolicy(PolicyNames.CanVerifyOrders, policy =>
            policy.Requirements.Add(new PermissionRequirement(PermissionCode.OrderVerify)));

        options.AddPolicy(PolicyNames.CanApproveOrders, policy =>
            policy.Requirements.Add(new PermissionRequirement(PermissionCode.OrderApprove)));

        options.AddPolicy(PolicyNames.CanViewReports, policy =>
            policy.Requirements.Add(new PermissionRequirement(PermissionCode.ReportCreate)));

        options.AddPolicy(PolicyNames.CanManageUsers, policy =>
            policy.Requirements.Add(new PermissionRequirement(PermissionCode.UserManage)));
    });

    services.AddSingleton<IAuthorizationHandler, PermissionHandler>();
    return services;
}
```

### Policy Name Constants

See: `../../eCommmerce.Common/Constants/PolicyNames.cs`

```csharp
public static class PolicyNames
{
    public const string CanManageProducts = "CanManageProducts";
    public const string CanVerifyOrders = "CanVerifyOrders";
    public const string CanApproveOrders = "CanApproveOrders";
    public const string CanViewReports = "CanViewReports";
    public const string CanManageUsers = "CanManageUsers";
}
```

No magic strings in controllers -- just reference the constant.

## How the Custom Permission Handler Works

Each policy has a `PermissionRequirement` -- a simple class that holds which permission code is needed:

See: `../Auth/PermissionRequirement.cs`

```csharp
public class PermissionRequirement : IAuthorizationRequirement
{
    public string PermissionCode { get; }

    public PermissionRequirement(string permissionCode)
    {
        PermissionCode = permissionCode;
    }
}
```

The handler checks if the user's claims include that permission:

See: `../Auth/PermissionHandler.cs`

```csharp
public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.HasClaim(AppConstants.PermissionClaimType, requirement.PermissionCode))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
```

That's it. It looks for a claim with type `"Permission"` and the required value. No database call -- permissions were baked into the cookie at login time (see Topics 17).

## The Permission List

See: `../../eCommmerce.Common/Enums/PermissionCode.cs`

```csharp
public static class PermissionCode
{
    public const string ProductView = "product-view";
    public const string ProductCreate = "product-create";
    public const string ProductEdit = "product-edit";
    public const string ProductDelete = "product-delete";
    public const string OrderView = "order-view";
    public const string OrderVerify = "order-verify";
    public const string OrderApprove = "order-approve";
    public const string ReportCreate = "report-create";
    public const string UserManage = "user-manage";
    // ... more
}
```

These are stored in the database and assigned to roles. When a user logs in, their role's permissions get loaded as claims.

## Using Policies in Controllers

```csharp
[Authorize(Policy = PolicyNames.CanManageProducts)]
public class ProductManagementController : Controller { }
```

Now if you want to change who can manage products, you update the role-permission mapping in the database -- not the code.

## AllowAnonymous -- Public Pages

Some pages need to be accessible without logging in (login page, registration, product catalog). Use `[AllowAnonymous]`:

```csharp
[Area("Storefront")]
[AllowAnonymous]
public class AuthController : Controller { }
```

See: `../Areas/Storefront/Controllers/AuthController.cs`

This overrides any `[Authorize]` on the controller or globally.

## The Big Picture

```
User logs in
  -> Permissions loaded from DB as claims
    -> Claims baked into cookie
      -> [Authorize(Policy = "X")] on controller
        -> PermissionHandler checks claims
          -> Allow or deny
```

No DB call on every request. The trade-off: if you change a user's permissions, they need to log out and back in to pick up the changes.

---

[<- Previous: Authentication with Cookies](./17-authentication-cookies.md) | [Back to Index](./README.md) | [Next: CORS Security ->](./19-cors-security.md)

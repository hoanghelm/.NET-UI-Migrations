using eCommmerce.Common.Helpers;
using eCommmerce.DataAccess.EF.Data;
using eCommmerce.DataAccess.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace eCommmerce.DataAccess.EF.Seeders;

public static class DataSeeder
{
    private static readonly Guid AdminRoleId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
    private static readonly Guid ManagerRoleId = Guid.Parse("a0000000-0000-0000-0000-000000000002");
    private static readonly Guid WarehouseRoleId = Guid.Parse("a0000000-0000-0000-0000-000000000003");
    private static readonly Guid UserRoleId = Guid.Parse("a0000000-0000-0000-0000-000000000004");

    private static readonly Guid PermProductView = Guid.Parse("b0000000-0000-0000-0000-000000000001");
    private static readonly Guid PermProductCreate = Guid.Parse("b0000000-0000-0000-0000-000000000002");
    private static readonly Guid PermProductEdit = Guid.Parse("b0000000-0000-0000-0000-000000000003");
    private static readonly Guid PermProductDelete = Guid.Parse("b0000000-0000-0000-0000-000000000004");
    private static readonly Guid PermCartView = Guid.Parse("b0000000-0000-0000-0000-000000000005");
    private static readonly Guid PermCartCheckout = Guid.Parse("b0000000-0000-0000-0000-000000000006");
    private static readonly Guid PermOrderView = Guid.Parse("b0000000-0000-0000-0000-000000000007");
    private static readonly Guid PermOrderVerify = Guid.Parse("b0000000-0000-0000-0000-000000000008");
    private static readonly Guid PermOrderApprove = Guid.Parse("b0000000-0000-0000-0000-000000000009");
    private static readonly Guid PermReportCreate = Guid.Parse("b0000000-0000-0000-0000-00000000000a");
    private static readonly Guid PermReportExport = Guid.Parse("b0000000-0000-0000-0000-00000000000b");
    private static readonly Guid PermUserManage = Guid.Parse("b0000000-0000-0000-0000-00000000000c");

    private static readonly Guid AdminUserId = Guid.Parse("c0000000-0000-0000-0000-000000000001");
    private static readonly Guid ManagerUserId = Guid.Parse("c0000000-0000-0000-0000-000000000002");
    private static readonly Guid WarehouseUserId = Guid.Parse("c0000000-0000-0000-0000-000000000003");
    private static readonly Guid User1Id = Guid.Parse("c0000000-0000-0000-0000-000000000004");
    private static readonly Guid User2Id = Guid.Parse("c0000000-0000-0000-0000-000000000005");

    private static readonly Guid CategoryElectronicsId = Guid.Parse("d0000000-0000-0000-0000-000000000001");
    private static readonly Guid CategoryOfficeId = Guid.Parse("d0000000-0000-0000-0000-000000000002");
    private static readonly Guid CategoryAccessoriesId = Guid.Parse("d0000000-0000-0000-0000-000000000003");

    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedRolesAsync(context);
        await SeedPermissionsAsync(context);
        await SeedRolePermissionsAsync(context);
        await SeedUsersAsync(context);
        await SeedCategoriesAsync(context);
        await SeedProductsAsync(context);
    }

    private static async Task SeedRolesAsync(AppDbContext context)
    {
        if (await context.Roles.AnyAsync()) return;

        var roles = new List<Role>
        {
            new() { Id = AdminRoleId, Name = "Admin", Description = "System administrator with full access" },
            new() { Id = ManagerRoleId, Name = "Manager", Description = "Manager who can approve orders and manage products" },
            new() { Id = WarehouseRoleId, Name = "Warehouse", Description = "Warehouse staff who can verify orders" },
            new() { Id = UserRoleId, Name = "User", Description = "Regular user who can browse and purchase" }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPermissionsAsync(AppDbContext context)
    {
        if (await context.Permissions.AnyAsync()) return;

        var permissions = new List<Permission>
        {
            new() { Id = PermProductView, Code = "product-view", Name = "View Products" },
            new() { Id = PermProductCreate, Code = "product-create", Name = "Create Products" },
            new() { Id = PermProductEdit, Code = "product-edit", Name = "Edit Products" },
            new() { Id = PermProductDelete, Code = "product-delete", Name = "Delete Products" },
            new() { Id = PermCartView, Code = "cart-view", Name = "View Cart" },
            new() { Id = PermCartCheckout, Code = "cart-checkout", Name = "Checkout Cart" },
            new() { Id = PermOrderView, Code = "order-view", Name = "View Orders" },
            new() { Id = PermOrderVerify, Code = "order-verify", Name = "Verify Orders" },
            new() { Id = PermOrderApprove, Code = "order-approve", Name = "Approve Orders" },
            new() { Id = PermReportCreate, Code = "report-create", Name = "Create Reports" },
            new() { Id = PermReportExport, Code = "report-export", Name = "Export Reports" },
            new() { Id = PermUserManage, Code = "user-manage", Name = "Manage Users" }
        };

        await context.Permissions.AddRangeAsync(permissions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRolePermissionsAsync(AppDbContext context)
    {
        if (await context.RolePermissions.AnyAsync()) return;

        var allPermissionIds = new[]
        {
            PermProductView, PermProductCreate, PermProductEdit, PermProductDelete,
            PermCartView, PermCartCheckout,
            PermOrderView, PermOrderVerify, PermOrderApprove,
            PermReportCreate, PermReportExport,
            PermUserManage
        };

        var managerPermissionIds = new[]
        {
            PermProductView, PermProductCreate, PermProductEdit,
            PermOrderView, PermOrderApprove,
            PermReportCreate, PermReportExport
        };

        var warehousePermissionIds = new[]
        {
            PermProductView, PermOrderView, PermOrderVerify
        };

        var userPermissionIds = new[]
        {
            PermProductView, PermCartView, PermCartCheckout, PermOrderView
        };

        var rolePermissions = new List<RolePermission>();

        foreach (var permId in allPermissionIds)
            rolePermissions.Add(new RolePermission { RoleId = AdminRoleId, PermissionId = permId });

        foreach (var permId in managerPermissionIds)
            rolePermissions.Add(new RolePermission { RoleId = ManagerRoleId, PermissionId = permId });

        foreach (var permId in warehousePermissionIds)
            rolePermissions.Add(new RolePermission { RoleId = WarehouseRoleId, PermissionId = permId });

        foreach (var permId in userPermissionIds)
            rolePermissions.Add(new RolePermission { RoleId = UserRoleId, PermissionId = permId });

        await context.RolePermissions.AddRangeAsync(rolePermissions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var users = new List<User>
        {
            new()
            {
                Id = AdminUserId,
                Username = "admin",
                Email = "admin@ecommerce.com",
                PasswordHash = PasswordHasher.Hash("Admin@123"),
                FullName = "System Administrator",
                RoleId = AdminRoleId,
                IsActive = true
            },
            new()
            {
                Id = ManagerUserId,
                Username = "manager",
                Email = "manager@ecommerce.com",
                PasswordHash = PasswordHasher.Hash("Manager@123"),
                FullName = "John Manager",
                RoleId = ManagerRoleId,
                IsActive = true
            },
            new()
            {
                Id = WarehouseUserId,
                Username = "warehouse",
                Email = "warehouse@ecommerce.com",
                PasswordHash = PasswordHasher.Hash("Warehouse@123"),
                FullName = "Jane Warehouse",
                RoleId = WarehouseRoleId,
                IsActive = true
            },
            new()
            {
                Id = User1Id,
                Username = "user1",
                Email = "user1@ecommerce.com",
                PasswordHash = PasswordHasher.Hash("User@123"),
                FullName = "Alice User",
                RoleId = UserRoleId,
                IsActive = true
            },
            new()
            {
                Id = User2Id,
                Username = "user2",
                Email = "user2@ecommerce.com",
                PasswordHash = PasswordHasher.Hash("User@123"),
                FullName = "Bob User",
                RoleId = UserRoleId,
                IsActive = true
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(AppDbContext context)
    {
        var existingIds = await context.Categories
            .Where(c => new[] { CategoryElectronicsId, CategoryOfficeId, CategoryAccessoriesId }.Contains(c.Id))
            .Select(c => c.Id)
            .ToListAsync();

        var categories = new List<Category>();

        if (!existingIds.Contains(CategoryElectronicsId))
            categories.Add(new() { Id = CategoryElectronicsId, Name = "Electronics", Description = "Electronic devices and gadgets", SortOrder = 1, IsActive = true });
        if (!existingIds.Contains(CategoryOfficeId))
            categories.Add(new() { Id = CategoryOfficeId, Name = "Office Supplies", Description = "Office and stationery supplies", SortOrder = 2, IsActive = true });
        if (!existingIds.Contains(CategoryAccessoriesId))
            categories.Add(new() { Id = CategoryAccessoriesId, Name = "Accessories", Description = "Computer and desk accessories", SortOrder = 3, IsActive = true });

        if (categories.Count > 0)
        {
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedProductsAsync(AppDbContext context)
    {
        if (await context.Products.AnyAsync()) return;

        var products = new List<Product>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with 15-inch display",
                SKU = "LAPTOP-PRO-15",
                Price = 1299.99m,
                StockQuantity = 50,
                CategoryId = CategoryElectronicsId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with long battery life",
                SKU = "MOUSE-WL-01",
                Price = 29.99m,
                StockQuantity = 200,
                CategoryId = CategoryElectronicsId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "USB-C Hub",
                Description = "7-in-1 USB-C hub with HDMI output",
                SKU = "HUB-USBC-7",
                Price = 49.99m,
                StockQuantity = 150,
                CategoryId = CategoryElectronicsId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Mechanical Keyboard",
                Description = "RGB mechanical keyboard with Cherry MX switches",
                SKU = "KB-MECH-RGB",
                Price = 149.99m,
                StockQuantity = 75,
                CategoryId = CategoryElectronicsId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Name = "Monitor Stand",
                Description = "Adjustable monitor stand with USB ports",
                SKU = "STAND-MON-01",
                Price = 79.99m,
                StockQuantity = 100,
                CategoryId = CategoryAccessoriesId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                Name = "Webcam HD",
                Description = "1080p HD webcam with built-in microphone",
                SKU = "CAM-HD-1080",
                Price = 89.99m,
                StockQuantity = 60,
                CategoryId = CategoryElectronicsId,
                IsActive = false
            },
            new()
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                Name = "Desk Lamp LED",
                Description = "Adjustable LED desk lamp with dimmer",
                SKU = "LAMP-LED-01",
                Price = 39.99m,
                StockQuantity = 120,
                CategoryId = CategoryOfficeId,
                IsActive = true
            },
            new()
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
                Name = "Notebook Pack",
                Description = "Pack of 5 premium notebooks",
                SKU = "NOTE-PACK-5",
                Price = 24.99m,
                StockQuantity = 300,
                CategoryId = CategoryOfficeId,
                IsActive = true
            }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}

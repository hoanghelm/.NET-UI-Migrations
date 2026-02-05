using eCommmerce.DataAccess.Entities;
using eCommmerce.DataAccess.Interfaces;

namespace eCommmerce.DataAccess.Repositories;

public class MockProductRepository : IProductRepository
{
    private readonly List<Product> _products;

    public MockProductRepository()
    {
        _products = GenerateMockData();
    }

    public Task<IEnumerable<Product>> GetAllAsync()
    {
        return Task.FromResult(_products.AsEnumerable());
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(product);
    }

    public Task<Product?> GetBySKUAsync(string sku)
    {
        var product = _products.FirstOrDefault(p =>
            p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(product);
    }

    public Task<Product> CreateAsync(Product product)
    {
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;
        _products.Add(product);
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateAsync(Product product)
    {
        var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct == null)
            return Task.FromResult<Product?>(null);

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.SKU = product.SKU;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.Category = product.Category;
        existingProduct.IsActive = product.IsActive;
        existingProduct.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<Product?>(existingProduct);
    }

    public Task<bool> DeleteAsync(Guid id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return Task.FromResult(false);

        _products.Remove(product);
        return Task.FromResult(true);
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        return Task.FromResult(_products.Any(p => p.Id == id));
    }

    private static List<Product> GenerateMockData()
    {
        return new List<Product>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with 15-inch display",
                SKU = "LAPTOP-PRO-15",
                Price = 1299.99m,
                StockQuantity = 50,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with long battery life",
                SKU = "MOUSE-WL-01",
                Price = 29.99m,
                StockQuantity = 200,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "USB-C Hub",
                Description = "7-in-1 USB-C hub with HDMI output",
                SKU = "HUB-USBC-7",
                Price = 49.99m,
                StockQuantity = 150,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Mechanical Keyboard",
                Description = "RGB mechanical keyboard with Cherry MX switches",
                SKU = "KB-MECH-RGB",
                Price = 149.99m,
                StockQuantity = 75,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new()
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                Name = "Monitor Stand",
                Description = "Adjustable monitor stand with USB ports",
                SKU = "STAND-MON-01",
                Price = 79.99m,
                StockQuantity = 100,
                Category = "Accessories",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new()
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                Name = "Webcam HD",
                Description = "1080p HD webcam with built-in microphone",
                SKU = "CAM-HD-1080",
                Price = 89.99m,
                StockQuantity = 60,
                Category = "Electronics",
                IsActive = false,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new()
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                Name = "Desk Lamp LED",
                Description = "Adjustable LED desk lamp with dimmer",
                SKU = "LAMP-LED-01",
                Price = 39.99m,
                StockQuantity = 120,
                Category = "Office",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
                Name = "Notebook Pack",
                Description = "Pack of 5 premium notebooks",
                SKU = "NOTE-PACK-5",
                Price = 24.99m,
                StockQuantity = 300,
                Category = "Office",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            }
        };
    }
}

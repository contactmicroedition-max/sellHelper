using SellHelper.Domain.Common;

namespace SellHelper.Domain.Entities;

public class Product : BaseEntity
{
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "USD";
    public int StockQuantity { get; private set; }
    public int LowStockThreshold { get; private set; } = 5;
    public string? ImageUrl { get; private set; }
    public bool IsActive { get; private set; } = true;

    public int ViewCount { get; private set; }
    public int SalesCount { get; private set; }
    public int EngagementCount { get; private set; }

    private Product() { }

    public Product(Guid ownerId, string name, decimal price, int stockQuantity, string? description = null,
        string currency = "USD", string? imageUrl = null, int lowStockThreshold = 5)
    {
        if (ownerId == Guid.Empty) throw new DomainException("OwnerId is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Product name is required.");
        if (price < 0) throw new DomainException("Price cannot be negative.");
        if (stockQuantity < 0) throw new DomainException("Stock cannot be negative.");

        OwnerId = ownerId;
        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        Currency = currency;
        StockQuantity = stockQuantity;
        ImageUrl = imageUrl;
        LowStockThreshold = lowStockThreshold;
    }

    public void Update(string name, string? description, decimal price, string? imageUrl, int lowStockThreshold)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Product name is required.");
        if (price < 0) throw new DomainException("Price cannot be negative.");

        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        ImageUrl = imageUrl;
        LowStockThreshold = lowStockThreshold;
        Touch();
    }

    public void AdjustStock(int delta)
    {
        if (StockQuantity + delta < 0) throw new DomainException("Insufficient stock.");
        StockQuantity += delta;
        Touch();
    }

    public bool IsLowStock => StockQuantity <= LowStockThreshold;

    public void RegisterView() { ViewCount++; Touch(); }
    public void RegisterSale(int quantity) { SalesCount += quantity; Touch(); }
    public void RegisterEngagement() { EngagementCount++; Touch(); }

    public void Deactivate() { IsActive = false; Touch(); }
}

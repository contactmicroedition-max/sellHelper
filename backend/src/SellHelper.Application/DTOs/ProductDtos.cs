namespace SellHelper.Application.DTOs;

public record CreateProductRequest(string Name, string? Description, decimal Price, int StockQuantity,
    string Currency = "USD", string? ImageUrl = null, int LowStockThreshold = 5);

public record UpdateProductRequest(string Name, string? Description, decimal Price, string? ImageUrl, int LowStockThreshold);

public record AdjustStockRequest(int Delta);

public record ProductDto(Guid Id, string Name, string? Description, decimal Price, string Currency,
    int StockQuantity, int LowStockThreshold, bool IsLowStock, string? ImageUrl,
    int ViewCount, int SalesCount, int EngagementCount, bool IsActive);

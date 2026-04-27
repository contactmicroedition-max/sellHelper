namespace SellHelper.Application.DTOs;

public record DashboardKpis(
    decimal RevenueToday,
    decimal RevenueThisWeek,
    decimal RevenueThisMonth,
    int OrdersToday,
    int OrdersThisWeek,
    int OrdersThisMonth,
    int CommentsThisWeek,
    int OrdersFromComments,
    double ConversionRate,
    int LowStockProductsCount);

public record ProductPerformanceDto(Guid ProductId, string Name, int ViewCount, int SalesCount,
    int EngagementCount, decimal Revenue);

public record SalesTrendPoint(DateTime DateUtc, decimal Revenue, int Orders);

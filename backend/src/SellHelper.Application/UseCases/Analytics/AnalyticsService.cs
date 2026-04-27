using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Analytics;

public class AnalyticsService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICommentRepository _comments;
    private readonly IDateTimeProvider _clock;

    public AnalyticsService(IOrderRepository orders, IProductRepository products,
        ICommentRepository comments, IDateTimeProvider clock)
    {
        _orders = orders;
        _products = products;
        _comments = comments;
        _clock = clock;
    }

    public async Task<DashboardKpis> GetDashboardAsync(Guid ownerId, CancellationToken ct = default)
    {
        var now = _clock.UtcNow;
        var startOfToday = now.Date;
        var startOfWeek = startOfToday.AddDays(-(int)startOfToday.DayOfWeek);
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var orders = await _orders.ListByOwnerAsync(ownerId, status: null, ct);
        var products = await _products.ListByOwnerAsync(ownerId, ct);
        var comments = await _comments.ListByOwnerAsync(ownerId, unrepliedOnly: null, ct);

        var paidStatuses = new[] { OrderStatus.Confirmed, OrderStatus.Shipped, OrderStatus.Delivered };

        decimal Sum(DateTime since) =>
            orders.Where(o => paidStatuses.Contains(o.Status) && o.CreatedAtUtc >= since).Sum(o => o.TotalAmount);
        int Count(DateTime since) =>
            orders.Count(o => paidStatuses.Contains(o.Status) && o.CreatedAtUtc >= since);

        var commentsThisWeek = comments.Count(c => c.CreatedAtUtc >= startOfWeek);
        var ordersFromComments = orders.Count(o => o.CreatedAtUtc >= startOfWeek &&
            comments.Any(c => c.ConvertedToOrder && c.Id == (o.Items.FirstOrDefault()?.Id ?? Guid.Empty)));

        var conversion = commentsThisWeek == 0 ? 0 :
            (double)comments.Count(c => c.ConvertedToOrder && c.CreatedAtUtc >= startOfWeek) / commentsThisWeek;

        return new DashboardKpis(
            RevenueToday: Sum(startOfToday),
            RevenueThisWeek: Sum(startOfWeek),
            RevenueThisMonth: Sum(startOfMonth),
            OrdersToday: Count(startOfToday),
            OrdersThisWeek: Count(startOfWeek),
            OrdersThisMonth: Count(startOfMonth),
            CommentsThisWeek: commentsThisWeek,
            OrdersFromComments: ordersFromComments,
            ConversionRate: conversion,
            LowStockProductsCount: products.Count(p => p.IsLowStock && p.IsActive));
    }

    public async Task<IReadOnlyList<ProductPerformanceDto>> GetProductPerformanceAsync(Guid ownerId, CancellationToken ct = default)
    {
        var products = await _products.ListByOwnerAsync(ownerId, ct);
        var orders = await _orders.ListByOwnerAsync(ownerId, status: null, ct);
        var paidStatuses = new[] { OrderStatus.Confirmed, OrderStatus.Shipped, OrderStatus.Delivered };

        return products.Select(p =>
        {
            var revenue = orders.Where(o => paidStatuses.Contains(o.Status))
                .SelectMany(o => o.Items)
                .Where(i => i.ProductId == p.Id)
                .Sum(i => i.LineTotal);
            return new ProductPerformanceDto(p.Id, p.Name, p.ViewCount, p.SalesCount, p.EngagementCount, revenue);
        }).ToList();
    }

    public async Task<IReadOnlyList<SalesTrendPoint>> GetSalesTrendAsync(Guid ownerId, int days, CancellationToken ct = default)
    {
        var now = _clock.UtcNow.Date;
        var since = now.AddDays(-Math.Max(1, days));
        var orders = await _orders.ListByOwnerAsync(ownerId, status: null, ct);
        var paidStatuses = new[] { OrderStatus.Confirmed, OrderStatus.Shipped, OrderStatus.Delivered };

        return orders
            .Where(o => paidStatuses.Contains(o.Status) && o.CreatedAtUtc >= since)
            .GroupBy(o => o.CreatedAtUtc.Date)
            .OrderBy(g => g.Key)
            .Select(g => new SalesTrendPoint(g.Key, g.Sum(o => o.TotalAmount), g.Count()))
            .ToList();
    }
}

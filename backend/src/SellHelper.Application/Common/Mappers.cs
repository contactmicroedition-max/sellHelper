using SellHelper.Application.DTOs;
using SellHelper.Domain.Entities;

namespace SellHelper.Application.Common;

public static class Mappers
{
    public static UserDto ToDto(this User u) =>
        new(u.Id, u.Email, u.FullName, u.BusinessName, u.PhoneNumber);

    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Currency, p.StockQuantity, p.LowStockThreshold,
            p.IsLowStock, p.ImageUrl, p.ViewCount, p.SalesCount, p.EngagementCount, p.IsActive);

    public static OrderDto ToDto(this Order o) =>
        new(o.Id, o.CustomerId, o.Customer?.DisplayName ?? string.Empty, o.Status, o.TotalAmount,
            o.Currency, o.Notes, o.CreatedAtUtc,
            o.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.LineTotal)).ToList());

    public static CommentDto ToDto(this Comment c) =>
        new(c.Id, c.Platform, c.ExternalPostId, c.ExternalCommentId, c.AuthorName, c.Content,
            c.DetectedIntent, c.ConvertedToOrder, c.Replied, c.PostedAtUtc);

    public static SubscriptionDto ToDto(this Subscription s, DateTime nowUtc) =>
        new(s.Id, s.PlanCode, s.MonthlyPrice, s.Currency, s.Status, s.StartedAtUtc,
            s.CurrentPeriodEndUtc, s.IsValid(nowUtc));

    public static AdCampaignDto ToDto(this AdCampaign a) =>
        new(a.Id, a.Name, a.Platform, a.Status, a.DailyBudget, a.Currency, a.Audience,
            a.StartDateUtc, a.EndDateUtc, a.Impressions, a.Clicks, a.Conversions, a.AmountSpent, a.ExternalCampaignId);
}

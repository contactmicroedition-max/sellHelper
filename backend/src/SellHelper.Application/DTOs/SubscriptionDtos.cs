using SellHelper.Domain.Enums;

namespace SellHelper.Application.DTOs;

public record StartSubscriptionRequest(string PlanCode, string SuccessUrl, string CancelUrl);
public record SubscriptionDto(Guid Id, string PlanCode, decimal MonthlyPrice, string Currency,
    SubscriptionStatus Status, DateTime StartedAtUtc, DateTime CurrentPeriodEndUtc, bool IsValid);
public record CheckoutResponse(string SessionId, string CheckoutUrl);

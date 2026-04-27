using SellHelper.Domain.Common;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; private set; }
    public string PlanCode { get; private set; } = string.Empty;
    public decimal MonthlyPrice { get; private set; }
    public string Currency { get; private set; } = "USD";
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartedAtUtc { get; private set; }
    public DateTime CurrentPeriodEndUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? StripeCustomerId { get; private set; }
    public string? StripeSubscriptionId { get; private set; }

    private Subscription() { }

    public Subscription(Guid userId, string planCode, decimal monthlyPrice, string currency,
        DateTime startedAtUtc, DateTime currentPeriodEndUtc, SubscriptionStatus status = SubscriptionStatus.Trial)
    {
        if (userId == Guid.Empty) throw new DomainException("UserId is required.");
        if (string.IsNullOrWhiteSpace(planCode)) throw new DomainException("Plan code is required.");
        if (monthlyPrice < 0) throw new DomainException("Price cannot be negative.");
        if (currentPeriodEndUtc <= startedAtUtc) throw new DomainException("Period end must be after start.");

        UserId = userId;
        PlanCode = planCode;
        MonthlyPrice = monthlyPrice;
        Currency = currency;
        StartedAtUtc = startedAtUtc;
        CurrentPeriodEndUtc = currentPeriodEndUtc;
        Status = status;
    }

    public bool IsValid(DateTime nowUtc) =>
        (Status == SubscriptionStatus.Active || Status == SubscriptionStatus.Trial)
        && CurrentPeriodEndUtc > nowUtc;

    public void Activate(string stripeCustomerId, string stripeSubscriptionId, DateTime newPeriodEndUtc)
    {
        StripeCustomerId = stripeCustomerId;
        StripeSubscriptionId = stripeSubscriptionId;
        Status = SubscriptionStatus.Active;
        CurrentPeriodEndUtc = newPeriodEndUtc;
        Touch();
    }

    public void Renew(DateTime newPeriodEndUtc)
    {
        if (newPeriodEndUtc <= CurrentPeriodEndUtc) throw new DomainException("Renewal date must be in the future.");
        CurrentPeriodEndUtc = newPeriodEndUtc;
        if (Status == SubscriptionStatus.Expired) Status = SubscriptionStatus.Active;
        Touch();
    }

    public void Cancel(DateTime nowUtc)
    {
        if (Status == SubscriptionStatus.Cancelled) return;
        Status = SubscriptionStatus.Cancelled;
        CancelledAtUtc = nowUtc;
        Touch();
    }

    public void Expire()
    {
        if (Status == SubscriptionStatus.Cancelled) return;
        Status = SubscriptionStatus.Expired;
        Touch();
    }
}

using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.Interfaces;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Subscriptions;

public record SubscriptionPlan(string Code, decimal MonthlyPrice, string StripePriceId);

public class SubscriptionService
{
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IUserRepository _users;
    private readonly IPaymentGateway _payments;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _uow;
    private readonly IReadOnlyDictionary<string, SubscriptionPlan> _plans;

    public SubscriptionService(ISubscriptionRepository subscriptions, IUserRepository users,
        IPaymentGateway payments, IDateTimeProvider clock, IUnitOfWork uow,
        IReadOnlyDictionary<string, SubscriptionPlan> plans)
    {
        _subscriptions = subscriptions;
        _users = users;
        _payments = payments;
        _clock = clock;
        _uow = uow;
        _plans = plans;
    }

    public async Task<Result<SubscriptionDto>> GetCurrentAsync(Guid userId, CancellationToken ct = default)
    {
        var sub = await _subscriptions.GetByUserIdAsync(userId, ct);
        if (sub is null) return Result<SubscriptionDto>.Failure("No subscription.", "NOT_FOUND");
        return Result<SubscriptionDto>.Success(sub.ToDto(_clock.UtcNow));
    }

    public async Task<Result<CheckoutResponse>> StartCheckoutAsync(Guid userId, StartSubscriptionRequest req, CancellationToken ct = default)
    {
        if (!_plans.TryGetValue(req.PlanCode, out var plan))
            return Result<CheckoutResponse>.Failure("Unknown plan.", "VALIDATION");

        var user = await _users.GetByIdAsync(userId, ct);
        if (user is null) return Result<CheckoutResponse>.Failure("User not found.", "NOT_FOUND");

        var customerId = await _payments.CreateOrGetCustomerAsync(user.Email, user.FullName, ct);
        var session = await _payments.CreateSubscriptionCheckoutAsync(
            customerId, plan.StripePriceId, req.SuccessUrl, req.CancelUrl, ct);

        return Result<CheckoutResponse>.Success(new CheckoutResponse(session.SessionId, session.CheckoutUrl));
    }

    public async Task<Result> CancelAsync(Guid userId, CancellationToken ct = default)
    {
        var sub = await _subscriptions.GetByUserIdAsync(userId, ct);
        if (sub is null) return Result.Failure("No subscription.", "NOT_FOUND");

        if (!string.IsNullOrEmpty(sub.StripeSubscriptionId))
            await _payments.CancelSubscriptionAsync(sub.StripeSubscriptionId, ct);

        sub.Cancel(_clock.UtcNow);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task ApplyWebhookActivationAsync(string stripeSubscriptionId, string stripeCustomerId,
        DateTime currentPeriodEndUtc, CancellationToken ct = default)
    {
        var sub = await _subscriptions.GetByStripeSubscriptionIdAsync(stripeSubscriptionId, ct);
        if (sub is null) return;
        sub.Activate(stripeCustomerId, stripeSubscriptionId, currentPeriodEndUtc);
        await _uow.SaveChangesAsync(ct);
    }
}

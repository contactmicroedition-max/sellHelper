using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.Common;

public class SubscriptionGuard
{
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IDateTimeProvider _clock;

    public SubscriptionGuard(ISubscriptionRepository subscriptions, IDateTimeProvider clock)
    {
        _subscriptions = subscriptions;
        _clock = clock;
    }

    public async Task<bool> HasActiveAccessAsync(Guid userId, CancellationToken ct = default)
    {
        var sub = await _subscriptions.GetByUserIdAsync(userId, ct);
        return sub is not null && sub.IsValid(_clock.UtcNow);
    }
}

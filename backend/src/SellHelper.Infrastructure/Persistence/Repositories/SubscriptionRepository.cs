using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly AppDbContext _db;
    public SubscriptionRepository(AppDbContext db) => _db = db;

    public Task<Subscription?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Subscription?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        _db.Subscriptions.FirstOrDefaultAsync(s => s.UserId == userId, ct);

    public Task<Subscription?> GetByStripeSubscriptionIdAsync(string stripeSubscriptionId, CancellationToken ct = default) =>
        _db.Subscriptions.FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubscriptionId, ct);

    public async Task AddAsync(Subscription subscription, CancellationToken ct = default) =>
        await _db.Subscriptions.AddAsync(subscription, ct);
}

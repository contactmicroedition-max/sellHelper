using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class AdCampaignRepository : IAdCampaignRepository
{
    private readonly AppDbContext _db;
    public AdCampaignRepository(AppDbContext db) => _db = db;

    public Task<AdCampaign?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.AdCampaigns.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<AdCampaign>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default) =>
        await _db.AdCampaigns.Where(a => a.OwnerId == ownerId)
            .OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);

    public async Task AddAsync(AdCampaign campaign, CancellationToken ct = default) =>
        await _db.AdCampaigns.AddAsync(campaign, ct);
}

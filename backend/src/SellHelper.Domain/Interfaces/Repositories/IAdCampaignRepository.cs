using SellHelper.Domain.Entities;

namespace SellHelper.Domain.Interfaces.Repositories;

public interface IAdCampaignRepository
{
    Task<AdCampaign?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<AdCampaign>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task AddAsync(AdCampaign campaign, CancellationToken ct = default);
}

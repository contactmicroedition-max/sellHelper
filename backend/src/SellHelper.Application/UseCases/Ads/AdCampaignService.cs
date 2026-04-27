using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.Interfaces;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Ads;

public class AdCampaignService
{
    private readonly IAdCampaignRepository _campaigns;
    private readonly IEnumerable<IAdsProvider> _providers;
    private readonly IUnitOfWork _uow;

    public AdCampaignService(IAdCampaignRepository campaigns, IEnumerable<IAdsProvider> providers, IUnitOfWork uow)
    {
        _campaigns = campaigns;
        _providers = providers;
        _uow = uow;
    }

    public async Task<IReadOnlyList<AdCampaignDto>> ListAsync(Guid ownerId, CancellationToken ct = default)
    {
        var items = await _campaigns.ListByOwnerAsync(ownerId, ct);
        return items.Select(a => a.ToDto()).ToList();
    }

    public async Task<Result<AdCampaignDto>> LaunchAsync(Guid ownerId, LaunchAdCampaignRequest req, CancellationToken ct = default)
    {
        var provider = _providers.FirstOrDefault(p => p.Platform == req.Platform);
        if (provider is null)
            return Result<AdCampaignDto>.Failure($"No ad provider for {req.Platform}.", "NOT_SUPPORTED");

        var campaign = new AdCampaign(ownerId, req.Name, req.Platform, req.DailyBudget, req.Currency,
            req.Audience, req.StartUtc, req.EndUtc, req.ProductId);
        await _campaigns.AddAsync(campaign, ct);

        try
        {
            var externalId = await provider.LaunchCampaignAsync(new AdLaunchRequest(
                req.Platform, req.AccessToken, req.Name, req.DailyBudget, req.Currency,
                req.Audience, req.StartUtc, req.EndUtc, req.PromotedPostId), ct);
            campaign.MarkActive(externalId);
        }
        catch
        {
            campaign.Fail();
            await _uow.SaveChangesAsync(ct);
            throw;
        }

        await _uow.SaveChangesAsync(ct);
        return Result<AdCampaignDto>.Success(campaign.ToDto());
    }

    public async Task<Result<AdCampaignDto>> RefreshMetricsAsync(Guid ownerId, Guid campaignId, string accessToken, CancellationToken ct = default)
    {
        var campaign = await _campaigns.GetByIdAsync(campaignId, ct);
        if (campaign is null || campaign.OwnerId != ownerId)
            return Result<AdCampaignDto>.Failure("Campaign not found.", "NOT_FOUND");
        if (string.IsNullOrEmpty(campaign.ExternalCampaignId))
            return Result<AdCampaignDto>.Failure("Campaign not yet active.", "VALIDATION");

        var provider = _providers.First(p => p.Platform == campaign.Platform);
        var snap = await provider.FetchMetricsAsync(accessToken, campaign.ExternalCampaignId, ct);
        campaign.UpdateMetrics(snap.Impressions, snap.Clicks, snap.Conversions, snap.AmountSpent);
        await _uow.SaveChangesAsync(ct);
        return Result<AdCampaignDto>.Success(campaign.ToDto());
    }

    public async Task<Result> PauseAsync(Guid ownerId, Guid campaignId, string accessToken, CancellationToken ct = default)
    {
        var campaign = await _campaigns.GetByIdAsync(campaignId, ct);
        if (campaign is null || campaign.OwnerId != ownerId)
            return Result.Failure("Campaign not found.", "NOT_FOUND");

        var provider = _providers.First(p => p.Platform == campaign.Platform);
        if (!string.IsNullOrEmpty(campaign.ExternalCampaignId))
            await provider.PauseAsync(accessToken, campaign.ExternalCampaignId, ct);
        campaign.Pause();
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }
}

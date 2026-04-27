using SellHelper.Application.Interfaces;
using SellHelper.Domain.Enums;

namespace SellHelper.Infrastructure.Integrations.Meta;

public class MetaAdsProvider : IAdsProvider
{
    private readonly SocialPlatform _platform;
    public MetaAdsProvider(SocialPlatform platform) => _platform = platform;
    public SocialPlatform Platform => _platform;

    public Task<string> LaunchCampaignAsync(AdLaunchRequest request, CancellationToken ct = default)
    {
        var id = $"camp_{Guid.NewGuid():N}".Substring(0, 24);
        return Task.FromResult(id);
    }

    public Task<AdMetricsSnapshot> FetchMetricsAsync(string accessToken, string externalCampaignId, CancellationToken ct = default) =>
        Task.FromResult(new AdMetricsSnapshot(0, 0, 0, 0));

    public Task PauseAsync(string accessToken, string externalCampaignId, CancellationToken ct = default) =>
        Task.CompletedTask;
}

public sealed class FacebookAdsProvider : MetaAdsProvider
{
    public FacebookAdsProvider() : base(SocialPlatform.Facebook) { }
}

public sealed class InstagramAdsProvider : MetaAdsProvider
{
    public InstagramAdsProvider() : base(SocialPlatform.Instagram) { }
}

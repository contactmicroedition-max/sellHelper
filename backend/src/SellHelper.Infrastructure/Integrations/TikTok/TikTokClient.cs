using SellHelper.Application.Interfaces;
using SellHelper.Domain.Enums;

namespace SellHelper.Infrastructure.Integrations.TikTok;

public class TikTokClient : ISocialPlatformClient
{
    public SocialPlatform Platform => SocialPlatform.TikTok;

    public Task<IReadOnlyList<SocialComment>> FetchCommentsAsync(string accessToken, string postId, CancellationToken ct = default)
    {
        IReadOnlyList<SocialComment> empty = Array.Empty<SocialComment>();
        return Task.FromResult(empty);
    }

    public Task ReplyToCommentAsync(string accessToken, string commentId, string message, CancellationToken ct = default) =>
        Task.CompletedTask;

    public Task SendDirectMessageAsync(string accessToken, string recipientPlatformId, string message, CancellationToken ct = default) =>
        Task.CompletedTask;
}

public class TikTokAdsProvider : IAdsProvider
{
    public SocialPlatform Platform => SocialPlatform.TikTok;

    public Task<string> LaunchCampaignAsync(AdLaunchRequest request, CancellationToken ct = default)
    {
        var id = $"tt_{Guid.NewGuid():N}".Substring(0, 24);
        return Task.FromResult(id);
    }

    public Task<AdMetricsSnapshot> FetchMetricsAsync(string accessToken, string externalCampaignId, CancellationToken ct = default) =>
        Task.FromResult(new AdMetricsSnapshot(0, 0, 0, 0));

    public Task PauseAsync(string accessToken, string externalCampaignId, CancellationToken ct = default) =>
        Task.CompletedTask;
}

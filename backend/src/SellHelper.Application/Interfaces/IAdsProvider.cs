using SellHelper.Domain.Enums;

namespace SellHelper.Application.Interfaces;

public record AdLaunchRequest(
    SocialPlatform Platform,
    string AccessToken,
    string Name,
    decimal DailyBudget,
    string Currency,
    string Audience,
    DateTime StartUtc,
    DateTime EndUtc,
    string? PromotedPostId);

public record AdMetricsSnapshot(int Impressions, int Clicks, int Conversions, decimal AmountSpent);

public interface IAdsProvider
{
    SocialPlatform Platform { get; }
    Task<string> LaunchCampaignAsync(AdLaunchRequest request, CancellationToken ct = default);
    Task<AdMetricsSnapshot> FetchMetricsAsync(string accessToken, string externalCampaignId, CancellationToken ct = default);
    Task PauseAsync(string accessToken, string externalCampaignId, CancellationToken ct = default);
}

using SellHelper.Domain.Enums;

namespace SellHelper.Application.DTOs;

public record LaunchAdCampaignRequest(
    string Name,
    SocialPlatform Platform,
    string AccessToken,
    decimal DailyBudget,
    string Currency,
    string Audience,
    DateTime StartUtc,
    DateTime EndUtc,
    Guid? ProductId,
    string? PromotedPostId);

public record AdCampaignDto(Guid Id, string Name, SocialPlatform Platform, AdCampaignStatus Status,
    decimal DailyBudget, string Currency, string Audience, DateTime StartDateUtc, DateTime EndDateUtc,
    int Impressions, int Clicks, int Conversions, decimal AmountSpent, string? ExternalCampaignId);

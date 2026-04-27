using SellHelper.Domain.Common;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Entities;

public class AdCampaign : BaseEntity
{
    public Guid OwnerId { get; private set; }
    public Guid? ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public SocialPlatform Platform { get; private set; }
    public decimal DailyBudget { get; private set; }
    public string Currency { get; private set; } = "USD";
    public string Audience { get; private set; } = string.Empty;
    public DateTime StartDateUtc { get; private set; }
    public DateTime EndDateUtc { get; private set; }
    public AdCampaignStatus Status { get; private set; } = AdCampaignStatus.Draft;
    public string? ExternalCampaignId { get; private set; }

    public int Impressions { get; private set; }
    public int Clicks { get; private set; }
    public int Conversions { get; private set; }
    public decimal AmountSpent { get; private set; }

    private AdCampaign() { }

    public AdCampaign(Guid ownerId, string name, SocialPlatform platform, decimal dailyBudget,
        string currency, string audience, DateTime startUtc, DateTime endUtc, Guid? productId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("OwnerId is required.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Campaign name is required.");
        if (dailyBudget <= 0) throw new DomainException("Daily budget must be positive.");
        if (endUtc <= startUtc) throw new DomainException("End date must be after start.");

        OwnerId = ownerId;
        Name = name.Trim();
        Platform = platform;
        DailyBudget = dailyBudget;
        Currency = currency;
        Audience = audience;
        StartDateUtc = startUtc;
        EndDateUtc = endUtc;
        ProductId = productId;
    }

    public void MarkActive(string externalCampaignId)
    {
        ExternalCampaignId = externalCampaignId;
        Status = AdCampaignStatus.Active;
        Touch();
    }

    public void Pause() { Status = AdCampaignStatus.Paused; Touch(); }
    public void Complete() { Status = AdCampaignStatus.Completed; Touch(); }
    public void Fail() { Status = AdCampaignStatus.Failed; Touch(); }

    public void UpdateMetrics(int impressions, int clicks, int conversions, decimal amountSpent)
    {
        Impressions = impressions;
        Clicks = clicks;
        Conversions = conversions;
        AmountSpent = amountSpent;
        Touch();
    }
}

using SellHelper.Domain.Common;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Entities;

public class Customer : BaseEntity
{
    public Guid OwnerId { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public SocialPlatform Platform { get; private set; }
    public string? PlatformUserId { get; private set; }

    private Customer() { }

    public Customer(Guid ownerId, string displayName, SocialPlatform platform,
        string? phoneNumber = null, string? address = null, string? platformUserId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("OwnerId is required.");
        if (string.IsNullOrWhiteSpace(displayName)) throw new DomainException("Customer name is required.");

        OwnerId = ownerId;
        DisplayName = displayName.Trim();
        Platform = platform;
        PhoneNumber = phoneNumber?.Trim();
        Address = address?.Trim();
        PlatformUserId = platformUserId;
    }

    public void Update(string displayName, string? phoneNumber, string? address)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new DomainException("Customer name is required.");
        DisplayName = displayName.Trim();
        PhoneNumber = phoneNumber?.Trim();
        Address = address?.Trim();
        Touch();
    }
}

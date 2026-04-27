using SellHelper.Domain.Common;

namespace SellHelper.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? BusinessName { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Subscription? Subscription { get; private set; }

    private readonly List<Product> _products = new();
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    private User() { }

    public User(string email, string passwordHash, string fullName, string? businessName = null, string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new DomainException("Email is required.");
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new DomainException("Password hash is required.");
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Full name is required.");

        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        FullName = fullName.Trim();
        BusinessName = businessName?.Trim();
        PhoneNumber = phoneNumber?.Trim();
    }

    public void AttachSubscription(Subscription subscription)
    {
        Subscription = subscription;
        Touch();
    }

    public void UpdateProfile(string fullName, string? businessName, string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Full name is required.");
        FullName = fullName.Trim();
        BusinessName = businessName?.Trim();
        PhoneNumber = phoneNumber?.Trim();
        Touch();
    }

    public void Deactivate()
    {
        IsActive = false;
        Touch();
    }
}

using Microsoft.Extensions.Options;
using SellHelper.Application.Interfaces;

namespace SellHelper.Infrastructure.Integrations.Stripe;

public class StripeOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
}

public class StripePaymentGateway : IPaymentGateway
{
    private readonly StripeOptions _options;

    public StripePaymentGateway(IOptions<StripeOptions> options) => _options = options.Value;

    public Task<string> CreateOrGetCustomerAsync(string email, string fullName, CancellationToken ct = default)
    {
        var id = $"cus_{Guid.NewGuid():N}".Substring(0, 24);
        return Task.FromResult(id);
    }

    public Task<CheckoutSession> CreateSubscriptionCheckoutAsync(string customerId, string priceCode,
        string successUrl, string cancelUrl, CancellationToken ct = default)
    {
        var sessionId = $"cs_{Guid.NewGuid():N}".Substring(0, 28);
        var url = $"https://checkout.stripe.com/c/pay/{sessionId}";
        return Task.FromResult(new CheckoutSession(sessionId, url));
    }

    public Task CancelSubscriptionAsync(string subscriptionId, CancellationToken ct = default) =>
        Task.CompletedTask;
}

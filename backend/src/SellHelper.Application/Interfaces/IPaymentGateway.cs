namespace SellHelper.Application.Interfaces;

public record CheckoutSession(string SessionId, string CheckoutUrl);

public interface IPaymentGateway
{
    Task<string> CreateOrGetCustomerAsync(string email, string fullName, CancellationToken ct = default);
    Task<CheckoutSession> CreateSubscriptionCheckoutAsync(string customerId, string priceCode, string successUrl, string cancelUrl, CancellationToken ct = default);
    Task CancelSubscriptionAsync(string subscriptionId, CancellationToken ct = default);
}

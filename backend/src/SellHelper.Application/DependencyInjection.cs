using Microsoft.Extensions.DependencyInjection;
using SellHelper.Application.Common;
using SellHelper.Application.UseCases.Ads;
using SellHelper.Application.UseCases.Analytics;
using SellHelper.Application.UseCases.Auth;
using SellHelper.Application.UseCases.Comments;
using SellHelper.Application.UseCases.Orders;
using SellHelper.Application.UseCases.Products;
using SellHelper.Application.UseCases.Subscriptions;

namespace SellHelper.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<ProductService>();
        services.AddScoped<OrderService>();
        services.AddScoped<CommentService>();
        services.AddScoped<SubscriptionService>();
        services.AddScoped<AdCampaignService>();
        services.AddScoped<AnalyticsService>();
        services.AddScoped<SubscriptionGuard>();
        return services;
    }
}

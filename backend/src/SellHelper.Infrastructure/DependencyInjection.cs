using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SellHelper.Application.Common;
using SellHelper.Application.Interfaces;
using SellHelper.Application.UseCases.Subscriptions;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;
using SellHelper.Infrastructure.Identity;
using SellHelper.Infrastructure.Integrations;
using SellHelper.Infrastructure.Integrations.Meta;
using SellHelper.Infrastructure.Integrations.Stripe;
using SellHelper.Infrastructure.Integrations.TikTok;
using SellHelper.Infrastructure.Persistence;
using SellHelper.Infrastructure.Persistence.Repositories;

namespace SellHelper.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("Postgres");
        var useInMemory = string.IsNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(opt =>
        {
            if (useInMemory)
                opt.UseInMemoryDatabase("sellhelper-dev");
            else
                opt.UseNpgsql(connectionString);
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IAdCampaignRepository, AdCampaignRepository>();

        services.Configure<JwtSettings>(config.GetSection("Jwt"));
        services.Configure<StripeOptions>(config.GetSection("Stripe"));

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IPaymentGateway, StripePaymentGateway>();
        services.AddSingleton<ICommentIntentClassifier, KeywordCommentClassifier>();

        services.AddScoped<ISocialPlatformClient, FacebookGraphClient>();
        services.AddScoped<ISocialPlatformClient, InstagramGraphClient>();
        services.AddScoped<ISocialPlatformClient, TikTokClient>();

        services.AddScoped<IAdsProvider, FacebookAdsProvider>();
        services.AddScoped<IAdsProvider, InstagramAdsProvider>();
        services.AddScoped<IAdsProvider, TikTokAdsProvider>();

        services.AddSingleton<IReadOnlyDictionary<string, SubscriptionPlan>>(_ =>
            new Dictionary<string, SubscriptionPlan>(StringComparer.OrdinalIgnoreCase)
            {
                ["BASIC"] = new("BASIC", 9.99m, "price_basic_monthly"),
                ["PRO"] = new("PRO", 29.99m, "price_pro_monthly"),
                ["BUSINESS"] = new("BUSINESS", 79.99m, "price_business_monthly")
            });

        return services;
    }
}

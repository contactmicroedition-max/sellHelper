using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SellHelper.Domain.Entities;

namespace SellHelper.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> b)
    {
        b.ToTable("subscriptions");
        b.HasKey(s => s.Id);
        b.Property(s => s.PlanCode).IsRequired().HasMaxLength(64);
        b.Property(s => s.MonthlyPrice).HasColumnType("numeric(18,2)");
        b.Property(s => s.Currency).HasMaxLength(3);
        b.Property(s => s.Status).HasConversion<int>();
        b.Property(s => s.StripeCustomerId).HasMaxLength(128);
        b.Property(s => s.StripeSubscriptionId).HasMaxLength(128);
        b.HasIndex(s => s.UserId).IsUnique();
        b.HasIndex(s => s.StripeSubscriptionId);
    }
}

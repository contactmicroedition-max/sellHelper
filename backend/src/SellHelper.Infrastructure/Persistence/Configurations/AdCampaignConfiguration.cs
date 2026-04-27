using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SellHelper.Domain.Entities;

namespace SellHelper.Infrastructure.Persistence.Configurations;

public class AdCampaignConfiguration : IEntityTypeConfiguration<AdCampaign>
{
    public void Configure(EntityTypeBuilder<AdCampaign> b)
    {
        b.ToTable("ad_campaigns");
        b.HasKey(a => a.Id);
        b.Property(a => a.Name).IsRequired().HasMaxLength(255);
        b.Property(a => a.Platform).HasConversion<int>();
        b.Property(a => a.Status).HasConversion<int>();
        b.Property(a => a.DailyBudget).HasColumnType("numeric(18,2)");
        b.Property(a => a.AmountSpent).HasColumnType("numeric(18,2)");
        b.Property(a => a.Currency).HasMaxLength(3);
        b.Property(a => a.Audience).HasMaxLength(1024);
        b.Property(a => a.ExternalCampaignId).HasMaxLength(128);
        b.HasIndex(a => a.OwnerId);
    }
}

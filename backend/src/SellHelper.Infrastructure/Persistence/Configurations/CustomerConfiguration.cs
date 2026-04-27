using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SellHelper.Domain.Entities;

namespace SellHelper.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.ToTable("customers");
        b.HasKey(c => c.Id);
        b.Property(c => c.DisplayName).IsRequired().HasMaxLength(255);
        b.Property(c => c.PhoneNumber).HasMaxLength(64);
        b.Property(c => c.Address).HasMaxLength(1024);
        b.Property(c => c.Platform).HasConversion<int>();
        b.Property(c => c.PlatformUserId).HasMaxLength(128);
        b.HasIndex(c => new { c.OwnerId, c.Platform, c.PlatformUserId });
    }
}

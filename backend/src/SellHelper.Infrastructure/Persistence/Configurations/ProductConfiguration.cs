using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SellHelper.Domain.Entities;

namespace SellHelper.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("products");
        b.HasKey(p => p.Id);
        b.Property(p => p.Name).IsRequired().HasMaxLength(255);
        b.Property(p => p.Description).HasMaxLength(2000);
        b.Property(p => p.Price).HasColumnType("numeric(18,2)");
        b.Property(p => p.Currency).HasMaxLength(3);
        b.Property(p => p.ImageUrl).HasMaxLength(2048);
        b.HasIndex(p => p.OwnerId);
    }
}

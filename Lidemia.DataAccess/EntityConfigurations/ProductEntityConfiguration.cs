// Created on 01/09/2026 13:30 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.HasIndex(x => new
        {
            x.IsVisible,
            x.IsActive
        });

        builder.AddBaseColumns<ProductEntity, long>();

        builder.Property(x => x.Sku).HasMaxLength(50);
        builder.Property(x => x.Title).HasMaxLength(250);

        builder.Property(x => x.Metadata).AsJsonb();
        builder.Property(x => x.Specification).AsJsonb();
        builder.Property(x => x.Slug).HasMaxLength(250);
        builder.Property(x => x.DeliveryTypes).AsJsonb();

        builder.HasOne(x => x.ReviewStats)
            .WithOne(x => x.Product)
            .HasForeignKey<ProductReviewStatsEntity>(e => e.ProductId);

        builder.HasOne(x => x.Parent);
    }
}
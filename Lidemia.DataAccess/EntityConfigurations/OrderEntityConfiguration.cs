// Created on 01/09/2026 15:04 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class OrderEntityConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.Property(x => x.Number).HasMaxLength(32);
        builder.Property(x => x.Metadata).AsJsonb();
        builder.Property(x => x.Comment).HasMaxLength(500);

        builder.HasMany(x => x.Items).WithOne(x => x.Order);

        builder.HasIndex(x => new { x.CustomerId, x.IsActive });

        builder.AddBaseColumns<OrderEntity, long>();
    }
}
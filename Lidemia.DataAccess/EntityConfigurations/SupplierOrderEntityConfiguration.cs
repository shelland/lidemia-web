// Created on 04/11/2026 14:40 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class SupplierOrderEntityConfiguration : IEntityTypeConfiguration<SupplierOrderEntity>
{
    public void Configure(EntityTypeBuilder<SupplierOrderEntity> builder)
    {
        builder.Property(x => x.Items).AsJsonb();

        builder.HasIndex(x => new
        {
            x.SupplierId,
            x.IsActive
        });

        builder.HasIndex(x => new
        {
            x.Status,
            x.SupplierId,
            x.IsActive
        });

        builder.HasIndex(x => new
        {
            x.Id,
            x.SupplierId,
            x.IsActive
        });

        builder.AddBaseColumns<SupplierOrderEntity, long>();
    }
}
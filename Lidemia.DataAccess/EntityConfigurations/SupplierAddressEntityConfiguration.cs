// Created on 18/09/2026 19:15 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class SupplierAddressEntityConfiguration : IEntityTypeConfiguration<SupplierAddressEntity>
{
    public void Configure(EntityTypeBuilder<SupplierAddressEntity> builder)
    {
        builder.Property(x => x.Comment).HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.SupplierId,
            x.IsActive
        });

        builder.AddBaseColumns<SupplierAddressEntity, long>();
    }
}
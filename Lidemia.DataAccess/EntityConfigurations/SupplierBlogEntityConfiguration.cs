// Created on 02/12/2026 23:05 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class SupplierBlogEntityConfiguration : IEntityTypeConfiguration<SupplierBlogEntity>
{
    public void Configure(EntityTypeBuilder<SupplierBlogEntity> builder)
    {
        builder.HasIndex(x => new
        {
            x.SupplierId,
            x.IsActive
        });

        builder.Property(x => x.Title).HasMaxLength(250);
        builder.Property(x => x.CoverUrl).HasMaxLength(250);

        builder.AddBaseColumns<SupplierBlogEntity, long>();
    }
}
// Created on 01/09/2026 14:59 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class CustomerEntityConfiguration : IEntityTypeConfiguration<CustomerEntity>
{
    public void Configure(EntityTypeBuilder<CustomerEntity> builder)
    {
        builder.Property(x => x.FirstName).HasMaxLength(250);
        builder.Property(x => x.LastName).HasMaxLength(250);

        builder.HasIndex(x => x.UserId).IsUnique();
        builder.Property(x => x.Metadata).AsJsonb();

        builder.AddBaseColumns<CustomerEntity, long>();
    }
}
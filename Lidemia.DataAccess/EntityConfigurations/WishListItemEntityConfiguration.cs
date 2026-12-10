// Created on 16/09/2026 18:38 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lidemia.DataAccess.EntityConfigurations;

public class WishListItemEntityConfiguration : IEntityTypeConfiguration<WishListItemEntity>
{
    public void Configure(EntityTypeBuilder<WishListItemEntity> builder)
    {
        builder.HasIndex(x => new
        {
            x.CustomerId,
            x.IsActive
        });

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.CustomerId
        }).IsUnique();

        builder.AddBaseColumns<WishListItemEntity, long>();
    }
}
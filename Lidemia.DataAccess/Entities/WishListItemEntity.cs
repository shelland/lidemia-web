// Created on 16/09/2026 18:37 by Laserson

using Lidemia.Core.Models.Base;
using Lidemia.DataAccess.Common.Abstract;

namespace Lidemia.DataAccess.Entities;

public class WishListItemEntity : IHasId<long>, IDbEntity
{
    public long Id { get; set; }

    public long CustomerId { get; set; }

    public CustomerEntity Customer { get; set; } = null!;

    public long ProductId { get; set; }

    public ProductEntity Product { get; set; } = null!;

    public int RowVersion { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreateDate { get; set; }

    public DateTimeOffset? UpdateDate { get; set; }
}
// Created on 02/12/2026 11:07 by Laserson

using Lidemia.Core.Enums;
using Lidemia.Core.Models.Base;
using Lidemia.DataAccess.Common.Abstract;

namespace Lidemia.DataAccess.Entities;

public class SupplierBlogEntity : IHasId<long>, IDbEntity
{
    public long Id { get; set; }

    public long SupplierId { get; set; }

    public SupplierEntity Supplier { get; set; } = null!;

    public string? Title { get; set; }

    public string? Content { get; set; }

    public SupplierBlogStatus Status { get; set; }

    public string? CoverUrl { get; set; }

    public int RowVersion { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreateDate { get; set; }

    public DateTimeOffset? UpdateDate { get; set; }
}
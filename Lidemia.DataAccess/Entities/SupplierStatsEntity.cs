// Created on 17/09/2026 21:52 by Laserson

using Lidemia.DataAccess.Common.Abstract;

namespace Lidemia.DataAccess.Entities;

public class SupplierStatsEntity : IDbEntity
{
    public long SupplierId { get; set; }

    public SupplierEntity Supplier { get; set; } = null!;

    public SupplierStatsDbPayload Stats { get; set; } = null!;

    public int RowVersion { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreateDate { get; set; }

    public DateTimeOffset? UpdateDate { get; set; }
}

public record SupplierStatsDbPayload
(
    int TotalOrders,
    double AverageRating,
    int TotalProducts
);
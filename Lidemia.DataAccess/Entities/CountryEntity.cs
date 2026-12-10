// Created on 02/10/2026 20:13 by Laserson

using Lidemia.Core.Models.Base;
using Lidemia.DataAccess.Common.Abstract;

namespace Lidemia.DataAccess.Entities;

public class CountryEntity : IHasId<long>, IDbEntity
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<RegionEntity> Regions { get; set; } = new HashSet<RegionEntity>();

    public int RowVersion { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreateDate { get; set; }

    public DateTimeOffset? UpdateDate { get; set; }
}
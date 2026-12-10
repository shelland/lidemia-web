// Created on 20/11/2021 12:43 by Andrey Laserson

using Lidemia.Core.Enums;
using Lidemia.Core.Models.Base;
using Lidemia.Core.Models.Misc.Meta;
using Lidemia.DataAccess.Common.Abstract;

namespace Lidemia.DataAccess.Entities;

public class OrderEntity : IDbEntity, IHasId<long>, IHasMetadata<OrderMetadata>
{
    public long Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public long CustomerId { get; set; }

    public CustomerEntity Customer { get; set; } = null!;

    public string? Comment { get; set; }

    public bool IsFinishConfirmed { get; set; }
    
    public OrderMetadata Metadata { get; set; } = null!;
    
    public ICollection<OrderItemEntity>? Items { get; set; }

    public CustomerAddressEntity? CustomerAddress { get; set; }

    public long? CustomerAddressId { get; set; }

    public decimal TotalSum { get; set; }

    public decimal? TotalSumDiscount { get; set; }

    public OrderStatus Status { get; set; }

    public int RowVersion { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset CreateDate { get; set; }

    public DateTimeOffset? UpdateDate { get; set; }
}
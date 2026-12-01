// Created on 30/11/2026 16:36 by Laserson

using Lidemia.Core.Enums;
using Lidemia.Core.Models.Misc;

namespace Lidemia.Core.Models.Dto;

public class CustomerOrdersFilterModel : PagingInfoModel
{
    public OrderStatus? Status { get; set; }
}
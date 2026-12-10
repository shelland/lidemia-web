// Created on 09/12/2026 13:55 by Laserson

using Lidemia.Resources.App;
using System.ComponentModel.DataAnnotations;

namespace Lidemia.Core.Enums;

public enum SupplierDeliveryType
{
    [Display(Name = "EnumSupplierSupplierDeliveryTypeSelfDelivery", ResourceType = typeof(AppResources))]
    SelfDelivery = 1,

    [Display(Name = "EnumSupplierSupplierDeliveryTypeTransportationCompany", ResourceType = typeof(AppResources))]
    TransportationCompany = 2
}
// Created on 09/12/2026 14:29 by Laserson

using Lidemia.Core.Enums;

namespace Lidemia.Core.Models.Dto;
//{"selfPickup":{"supplierAddressId":"2"},"supplierDelivery":{}}
public record ProductDeliveryRequestDto
(
    SelfPickup? SelfPickup,
    SupplierDelivery? SupplierDelivery
);

public record SelfPickup
(
    long SupplierAddressId
);

public record SupplierDelivery
(
    IEnumerable<SupplierDeliveryItem> Items
);

public record SupplierDeliveryItem
(
    SupplierDeliveryType DeliveryType,
    long? RegionId,
    long? CityId,
    decimal? Price
);
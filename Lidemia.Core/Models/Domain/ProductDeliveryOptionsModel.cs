// Created on 09/12/2026 14:25 by Laserson

using Lidemia.Core.Enums;

namespace Lidemia.Core.Models.Domain;

public record ProductDeliveryOptionsModel
(
    SelfPickupDeliveryOptions? SelfPickupDelivery,
    SupplierDeliveryOptions? SupplierDelivery
);

public record SelfPickupDeliveryOptions
(
    long SupplierAddressId
);

public record SupplierDeliveryOptions
(
    IEnumerable<SupplierDeliveryItemOption> Options
);

public record SupplierDeliveryItemOption
(
    SupplierDeliveryType DeliveryType,
    long RegionId,
    long CityId,
    decimal? Price,
    string? Comment
);
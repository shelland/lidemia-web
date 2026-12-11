// Created on 09/12/2026 13:52 by Laserson

using Lidemia.Core.Enums;

namespace Lidemia.DataAccess.Entities.Misc;

public record ProductDeliveryDbModel
(
    SelfPickupDeliveryDbOptions? SelfPickupDelivery,
    SupplierDeliveryDbOptions? SupplierDelivery
)
{
    public static ProductDeliveryDbModel Default => new(SelfPickupDelivery: null, SupplierDelivery: null);
};

public record SelfPickupDeliveryDbOptions
(
    long SupplierAddressId
);

public record SupplierDeliveryDbOptions
(
    IEnumerable<SupplierDeliveryItemDbOption> Options
);

public record SupplierDeliveryItemDbOption
(
    SupplierDeliveryType DeliveryType,
    long RegionId,
    long CityId,
    decimal? Price,
    string? Comment
);
// Created on 14/09/2026 20:35 by Laserson

using Lidemia.Core.Enums;
using Lidemia.Core.Models.Domain;

namespace Lidemia.Core.Models.Service;

public record SaveProductModel
(
    long? Id,
    long? ParentId,
    string? Title,
    string? Description,
    string? ShortDescription,
    ProductAvailabilityType? AvailabilityType,
    ProductPriceUnit? PriceUnit,
    string[]? Tags,
    decimal? Price,
    decimal? DiscountPrice,
    bool? HasCurrentDiscount,
    DateTimeOffset? DiscountStartDate,
    DateTimeOffset? DiscountEndDate,
    decimal? MinQuantity,
    decimal? MaxQuantity,
    string? Sku,
    long? PrimaryPhotoId,
    string? Slug,
    ProductDeliveryOptionsModel? DeliveryTypes,
    long? CategoryId,
    IEnumerable<KeyValuePair<string, string>> Specification
);
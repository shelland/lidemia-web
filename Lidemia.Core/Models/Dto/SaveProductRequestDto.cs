// Created on 30/09/2026 18:26 by Laserson

using Lidemia.Core.Enums;
using Lidemia.Core.Extensions;
using Lidemia.Core.Helpers;
using System.Text.Json;

namespace Lidemia.Core.Models.Dto;

public record SaveProductRequestDto
(
    long? Id,
    long? ParentId,
    string? Title,
    string? Description,
    string? ShortDescription,
    ProductAvailabilityType? AvailabilityType,
    ProductPriceUnit? PriceUnit,
    bool? HasCurrentDiscount,
    decimal? Price,
    decimal? DiscountPrice,
    DateTime? DiscountStartDate,
    DateTime? DiscountEndDate,
    decimal? MinQuantity,
    decimal? MaxQuantity,
    string[]? Tags,
    string? Sku,
    long? PrimaryPhotoId,
    long[]? RemovedPhotoIds,
    string DeliveryTypes,
    long? CategoryId,
    string Specification
)
{
    public IEnumerable<KeyValuePair<string, string>> SpecParsed => JsonSerializer.Deserialize<IEnumerable<KeyValuePair<string, string>>>(Specification, CommonJsonOptions.Options).NotNull();

    public ProductDeliveryRequestDto DeliveryTypesParsed =>
        JsonSerializer.Deserialize<ProductDeliveryRequestDto>(DeliveryTypes, CommonJsonOptions.Options).NotNull();
}
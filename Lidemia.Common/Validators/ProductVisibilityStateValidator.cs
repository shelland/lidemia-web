// Created on 04/12/2026 13:23 by Laserson

using FluentValidation;
using Lidemia.DataAccess.Entities;

namespace Lidemia.Common.Validators;

public class ProductVisibilityStateValidator : AbstractValidator<ProductEntity>
{
    public ProductVisibilityStateValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithErrorCode("errors.product.setVisible.titleEmpty");
        RuleFor(x => x.Description).NotEmpty().WithErrorCode("errors.product.setVisible.descriptionEmpty");
        RuleFor(x => x.AvailabilityType).NotNull().WithErrorCode("errors.product.setVisible.availabilityTypeEmpty");
        RuleFor(x => x.CategoryId).NotNull().WithErrorCode("errors.product.setVisible.categoryEmpty");
        RuleFor(x => x.DeliveryTypes).NotNull().WithErrorCode("errors.product.setVisible.deliveryTypeEmpty");
        RuleFor(x => x.Price).NotNull().WithErrorCode("errors.product.setVisible.priceEmpty");
        RuleFor(x => x.PrimaryPhotoId).NotNull().WithErrorCode("errors.product.setVisible.primaryPhotoEmpty");
        RuleFor(x => x.PriceUnit).NotNull().WithErrorCode("product.errors.setVisible.priceUnitEmpty");
    }
}
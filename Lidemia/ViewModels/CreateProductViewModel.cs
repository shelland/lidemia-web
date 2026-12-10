// Created on 29/09/2026 21:44 by Laserson

using Lidemia.Core.Models.Domain;

namespace Lidemia.ViewModels;

public record CreateProductViewModel
(
    ProductModel? Product,
    IEnumerable<PhotoModel> Photos,
    IEnumerable<ProductCategoryModel> Categories,
    IEnumerable<SupplierAddressModel> SupplierAddresses,
    IEnumerable<CityModel> Cities,
    IEnumerable<RegionModel> Regions,
    IEnumerable<CountryModel> Countries
);
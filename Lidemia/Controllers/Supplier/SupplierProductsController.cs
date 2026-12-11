// Created on 03/09/2026 20:28 by Laserson

using FluentValidation;
using Lidemia.Common.BusinessLogic.Services.App.Abstract;
using Lidemia.Common.BusinessLogic.Services.Data.Abstract;
using Lidemia.Core.Attributes;
using Lidemia.Core.Enums;
using Lidemia.Core.Extensions;
using Lidemia.Core.Models.Bus;
using Lidemia.Core.Models.Domain;
using Lidemia.Core.Models.Dto;
using Lidemia.Core.Models.Misc;
using Lidemia.Core.Models.Service;
using Lidemia.Resources.App;
using Lidemia.ViewModels;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Lidemia.Controllers.Supplier;

[SupplierAuthorize]
[Route("Supplier/Products")]
public class SupplierProductsController : BaseController
{
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp"];
    private readonly IProductService productService;
    private readonly IValidator<SaveProductRequestDto> validator;
    private readonly IObjectStorageService objectStorageService;
    private readonly IPublishEndpoint publishEndpoint;
    private readonly IProductPhotoService productPhotoService;
    private readonly IProductCategoryService productCategoryService;
    private readonly ISupplierAddressService supplierAddressService;
    private readonly ICountryService countryService;
    private readonly IRegionService regionService;
    private readonly ICityService cityService;
    private readonly IStringLocalizer<AppResources> localizer;
    private readonly ILogger<SupplierProductsController> logger;

    public SupplierProductsController(IProductService productService,
        IValidator<SaveProductRequestDto> validator,
        IObjectStorageService objectStorageService,
        IPublishEndpoint publishEndpoint,
        IProductPhotoService productPhotoService,
        IProductCategoryService productCategoryService,
        ISupplierAddressService supplierAddressService,
        ICountryService countryService,
        IRegionService regionService,
        ICityService cityService,
        IStringLocalizer<AppResources> localizer,
        ILogger<SupplierProductsController> logger)
    {
        this.productService = productService;
        this.validator = validator;
        this.objectStorageService = objectStorageService;
        this.publishEndpoint = publishEndpoint;
        this.productPhotoService = productPhotoService;
        this.productCategoryService = productCategoryService;
        this.supplierAddressService = supplierAddressService;
        this.countryService = countryService;
        this.regionService = regionService;
        this.cityService = cityService;
        this.localizer = localizer;
        this.logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] PagingInfoModel pagingInfo, CancellationToken cancellationToken)
    {
        var products = await this.productService.GetSupplierProducts(RequireEntityId, pagingInfo, cancellationToken);
        return View(products);
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var countries = await this.countryService.GetCountries(cancellationToken);
        var regions = await this.regionService.GetRegions(null, cancellationToken);
        var cities = await this.cityService.GetCities(null, cancellationToken);
        var supplierAddresses = await this.supplierAddressService.GetAddresses([RequireEntityId], cancellationToken);

        return View(new CreateProductViewModel(null, [], await GetCategories(cancellationToken), supplierAddresses, cities, regions, countries));
    }

    [HttpGet("Edit/{id:long}")]
    public async Task<IActionResult> Edit([FromRoute] long id, CancellationToken cancellationToken)
    {
        var product = await this.productService.GetById(id, cancellationToken);

        if (product == null || product.Supplier.NotNull().Id != RequireEntityId)
        {
            return RedirectToAction("Index");
        }

        var countries = await this.countryService.GetCountries(cancellationToken);
        var regions = await this.regionService.GetRegions(null, cancellationToken);
        var cities = await this.cityService.GetCities(null, cancellationToken);

        var photos = await this.productPhotoService.GetProductPhotos(id, cancellationToken);
        var supplierAddresses = await this.supplierAddressService.GetAddresses([RequireEntityId], cancellationToken);

        var allRegionsNode = new RegionModel
        {
            Id = -1,
            Name = this.localizer["SupplierProductsDeliveryAllRegions"]
        };

        var allCitiesNode = new CityModel
        {
            Id = -1,
            Name = this.localizer["SupplierProductsDeliveryAllCities"]
        };

        var viewModel = new CreateProductViewModel(
            Product: product,
            Photos: photos,
            Categories: await GetCategories(cancellationToken),
            SupplierAddresses:
            supplierAddresses,
            Cities: cities.Prepend(allCitiesNode),
            Regions: regions.Prepend(allRegionsNode),
            Countries: countries);

        return View("Create", viewModel);
    }

    [HttpPost]
    public async Task<ResultInfo> Save([FromForm] SaveProductRequestDto request, [FromForm] List<IFormFile>? images, CancellationToken cancellationToken)
    {
        var validationResult = await this.validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            return new ErrorResultInfo(validationResult.GetErrors());
        }

        var result = await this.productService.Save(RequireEntityId, request, cancellationToken);

        if (!result.IsSuccess)
        {
            return new ErrorResultInfo(result.Errors.Select(x => x.Message));
        }

        if (request.RemovedPhotoIds is { Length: > 0 })
        {
            var removedPhotos = await this.productPhotoService.RemoveProductPhotos(result.Value, request.RemovedPhotoIds, cancellationToken);
            this.logger.LogInformation("Removed {Count} photos from product {ProductId}", removedPhotos, result.Value);
        }

        var uploadedImages = await this.UploadProductImages(result.Value, images, cancellationToken);

        if (uploadedImages.Any())
        {
            await this.publishEndpoint.Publish(
                new ProductPhotosUploadedBusEventModel(
                    ProductId: result.Value,
                    UserId: RequireUserId,
                    IsPrimary: false,
                    Results: uploadedImages),
                cancellationToken);
        }

        return new ResultInfo<IEnumerable<ObjectStorageUploadResult>>(uploadedImages);
    }

    [HttpPost("SetVisibility")]
    public async Task<ResultInfo> SetVisibility([FromBody] SetProductVisibilityRequestDto request, CancellationToken cancellationToken)
    {
        var result = await this.productService.SetProductVisibility(RequireEntityId, request, cancellationToken);
        return result.IsSuccess ? ResultInfo.Ok : new ErrorResultInfo(result.Errors.Select(x => x.Message));
    }

    private async Task<IReadOnlyList<ObjectStorageUploadResult>> UploadProductImages(long productId, List<IFormFile>? images,
        CancellationToken cancellationToken)
    {
        var uploads = new List<ObjectStorageUploadResult>();

        if (images is not { Count: > 0 })
        {
            return uploads;
        }

        var tags = new Dictionary<string, string>
        {
            ["product-id"] = productId.ToString()
        };

        foreach (var image in images)
        {
            if (image.Length == 0)
            {
                continue;
            }

            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            if (!AllowedImageExtensions.Contains(extension))
            {
                this.logger.LogWarning("Image {Name} was skipped because of unsupported extension {Extension}", image.FileName, extension);
                continue;
            }

            var fileName = $"{Guid.NewGuid():N}{extension}";

            await using var content = image.OpenReadStream();

            var uploadResult = await this.objectStorageService.Upload(content, ObjectStoragePayloadType.ProductPhoto, fileName, tags, cancellationToken);
            uploads.Add(uploadResult);
        }

        this.logger.LogInformation("Uploaded {Count} images for product {ProductId}", uploads.Count, productId);

        return uploads;
    }

    private async Task<IReadOnlyList<ProductCategoryModel>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = (await this.productCategoryService.GetCategories(cancellationToken)).ToList();
        var newCategories = categories.ToLookup(x => x.Parent?.Id);

        foreach (var c in categories)
        {
            c.Children = newCategories[c.Id].ToList();
        }

        var roots = newCategories[null].ToList(); // ParentId == null
        return roots;
    }
}
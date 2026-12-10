// Created on 02/09/2026 20:09 by Laserson

using FluentResults;
using Lidemia.Core.Enums;
using Lidemia.Core.Models.Domain;
using Lidemia.Core.Models.Dto;
using Lidemia.Core.Models.Misc;

namespace Lidemia.Common.BusinessLogic.Services.Data.Abstract;

public interface IProductService
{
    Task<ProductModel?> GetById(long id, CancellationToken cancellationToken);

    Task<BasePagedListModel<ProductModel>> GetPublicList(ProductsListFilterModel filter, long[] searchIds, CancellationToken cancellationToken);

    Task<BasePagedListModel<ProductModel>> GetSupplierProducts(long id, PagingInfoModel pagingInfo, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductModel>> GetSupplierCatalog(long supplierId, CancellationToken cancellationToken);

    Task<Result<long>> Save(long supplierId, SaveProductRequestDto request, CancellationToken cancellationToken);

    Task<Result<(int Enabled, int Disabled)>> EnablePendingDiscounts(CancellationToken cancellationToken);

    Task<Result> SetProductVisibility(long supplierId, SetProductVisibilityRequestDto request, CancellationToken cancellationToken);

    Task<IEnumerable<ProductModel>> GetProducts(IEnumerable<long> ids, IEnumerable<ProductAvailabilityType>? productAvailabilityType,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LightProductModel>> GetRelatedProducts(long categoryId, long currentProductId, int count = 3, CancellationToken cancellationToken = default);

    Task<IEnumerable<ProductMainInfoModel>> GetProductsForSearchIndex(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<long>> ReduceQty(IDictionary<long, int> items, CancellationToken cancellationToken);

    Task<long> GetProductSupplier(long productId, CancellationToken cancellationToken);
}
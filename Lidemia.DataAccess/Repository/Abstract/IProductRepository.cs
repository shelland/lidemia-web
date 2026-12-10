// Created on 01/09/2026 14:39 by Laserson

using FluentResults;
using Lidemia.Core.Enums;
using Lidemia.Core.Models.Dto;
using Lidemia.Core.Models.Misc;
using Lidemia.Core.Models.Service;
using Lidemia.DataAccess.Common.Abstract;
using Lidemia.DataAccess.Entities;
using X.PagedList;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface IProductRepository : IRepository<ProductEntity, long>
{
    Task<IPagedList<ProductEntity>> GetPublicList(ProductsListFilterModel filterModel, long[] searchIds, CancellationToken cancellationToken = default);

    Task<IPagedList<ProductEntity>> GetSupplierProducts(long id, PagingInfoModel? pagingInfoModel = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductEntity>> GetSupplierCatalog(long supplierId, int limit, CancellationToken cancellationToken);

    Task<ProductEntity?> GetByIdPublic(long key, CancellationToken cancellation);

    Task<Result<long>> Save(long supplierId, SaveProductModel model, CancellationToken cancellationToken);

    Task<Result<(int Enabled, int Disabled)>> EnablePendingDiscounts(DateTimeOffset now, CancellationToken cancellationToken);

    Task SetProductVisibility(long productId, bool isVisible, CancellationToken cancellationToken);

    Task<IEnumerable<ProductEntity>> GetProducts(IEnumerable<long> ids, IEnumerable<ProductAvailabilityType>? productAvailabilityType,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LightProductModel>> GetRelatedProducts(long categoryId, long currentProductId, int count = 3,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<ProductEntity>> GetProductsForSearchIndex(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<long>> ReduceQty(IDictionary<long, int> items, CancellationToken cancellationToken);

    Task<long> GetProductSupplier(long productId, CancellationToken cancellationToken);
}
// Created on 03/09/2026 18:56 by Laserson

using FluentResults;
using Lidemia.Core.Models.Dto;
using Lidemia.DataAccess.Common.Abstract;
using Lidemia.DataAccess.Entities;
using X.PagedList;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface IWishListItemRepository : IRepository<WishListItemEntity, long>
{
    Task<int> CountUserLists(long customerId, CancellationToken cancellationToken);

    Task AddItem(long customerId, long productId, CancellationToken cancellationToken);

    Task<IPagedList<WishListItemEntity>> GetCustomerWishList(long customerId, CustomerWishListFilterModel filter, CancellationToken cancellationToken);

    Task<Result> RemoveItem(long productId, long customerId, CancellationToken cancellationToken);
}
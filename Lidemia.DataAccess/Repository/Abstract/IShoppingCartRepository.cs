// Created on 03/09/2026 18:56 by Laserson

using Lidemia.DataAccess.Common.Abstract;
using Lidemia.DataAccess.Entities;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface IShoppingCartRepository : IRepository<ShoppingCartEntity, long>
{
    Task<ShoppingCartEntity?> GetCustomerShoppingCart(long customerId, CancellationToken cancellationToken);

    Task AddProduct(long customerId, long productId, int qty, CancellationToken cancellationToken);

    Task<Dictionary<long, int>?> GetListItems(long customerId, CancellationToken cancellationToken);

    Task ClearCart(long customerId, CancellationToken cancellationToken);
}
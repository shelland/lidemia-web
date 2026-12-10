// Created on 03/09/2026 18:57 by Laserson

using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Context;
using Lidemia.DataAccess.Entities;
using Lidemia.DataAccess.Entities.Misc;
using Lidemia.DataAccess.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace Lidemia.DataAccess.Repository;

[ServiceDescriptor<IShoppingCartRepository>(ServiceLifetime.Scoped)]
public class ShoppingCartRepository : IShoppingCartRepository
{
    private readonly LidemiaDbContext context;

    public ShoppingCartRepository(LidemiaDbContext context)
    {
        this.context = context;
    }

    public Task<ShoppingCartEntity?> GetById(long key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task Delete(long key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ShoppingCartEntity?> GetCustomerShoppingCart(long customerId, CancellationToken cancellationToken)
    {
        return this.context.ShoppingCarts.AsActive().FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);
    }

    public async Task AddProduct(long customerId, long productId, int qty, CancellationToken cancellationToken)
    {
        var cart = await this.context.ShoppingCarts
            .AsActive()
            .FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);

        if (cart == null)
        {
            cart = new ShoppingCartEntity
            {
                CustomerId = customerId,
                Items = [new ShoppingCartItemDbModel(ProductId: productId, Qty: qty)]
            };

            this.context.ShoppingCarts.Add(cart);
            await this.context.SaveChangesAsync(cancellationToken);
        }
        else
        {
            var currentItems = cart.Items.ToDictionary(x => x.ProductId, x => x.Qty);
            currentItems[productId] = qty;

            var newDbItems = currentItems.Select(x => new ShoppingCartItemDbModel(ProductId: x.Key, Qty: x.Value));

            await this.context.ShoppingCarts.AsActive()
                .Where(x => x.CustomerId == customerId)
                .ExecuteUpdateAsync(x => x.SetProperty(e => e.Items, newDbItems)
                        .SetProperty(e => e.UpdateDate, DateTimeOffset.UtcNow),
                    cancellationToken: cancellationToken);
        }
    }

    public async Task<Dictionary<long, int>?> GetListItems(long customerId, CancellationToken cancellationToken)
    {
        var items = await this.context.ShoppingCarts.AsActive().FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken: cancellationToken);
        return items?.Items.ToDictionary(x => x.ProductId, x => x.Qty);
    }

    public Task ClearCart(long customerId, CancellationToken cancellationToken)
    {
        return this.context.ShoppingCarts
            .Where(x => x.CustomerId == customerId)
            .ExecuteUpdateAsync(x => x.SetProperty(e => e.Items, []).SetProperty(e => e.UpdateDate, DateTimeOffset.UtcNow),
                cancellationToken: cancellationToken);
    }
}
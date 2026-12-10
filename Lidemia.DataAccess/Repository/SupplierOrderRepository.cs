// Created on 04/11/2026 14:01 by Laserson

using FluentResults;
using Lidemia.Core.Enums;
using Lidemia.Core.Errors;
using Lidemia.Core.Extensions;
using Lidemia.Core.Models.Dto;
using Lidemia.Core.Models.Misc;
using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Context;
using Lidemia.DataAccess.Entities;
using Lidemia.DataAccess.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using X.PagedList;

namespace Lidemia.DataAccess.Repository;

[ServiceDescriptor<ISupplierOrderRepository>(ServiceLifetime.Scoped)]
public class SupplierOrderRepository : ISupplierOrderRepository
{
    private readonly LidemiaDbContext context;

    public SupplierOrderRepository(LidemiaDbContext context)
    {
        this.context = context;
    }

    public Task<SupplierOrderEntity?> GetById(long key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task Delete(long key, CancellationToken cancellationToken)
    {
        return this.context.SupplierOrders.ExecuteUpdateAsync(x => x.SetProperty(e => e.IsActive, false), cancellationToken);
    }

    public async Task<Result<long>> Create(long supplierId, long? supplierAddressId, long? customerAddressId,
        IEnumerable<(long ProductId, int Quantity, Price PriceForSingle, Price? DiscountPriceForSingle)> items,
        long orderId,
        CancellationToken cancellationToken)
    {
        var entity = new SupplierOrderEntity
        {
            SupplierId = supplierId,
            OrderId = orderId,
            Status = OrderStatus.New,
            CustomerAddressId = customerAddressId,
            SupplierAddressId = supplierAddressId,
            Items = new SupplierOrderItems(items.Select(x => new SupplierOrderItem(
                ProductId: x.ProductId,
                Quantity: x.Quantity,
                PriceForSingle: x.PriceForSingle.Value,
                DiscountPriceForSingle: x.DiscountPriceForSingle?.Value
            )).ToList()),
        };

        this.context.SupplierOrders.Add(entity);
        await this.context.SaveChangesAsync(cancellationToken);

        return Result.Ok(entity.Id);
    }

    public async Task<IPagedList<SupplierOrderEntity>> GetSupplierOrders(long supplierId, SupplierOrdersFilterModel filter, CancellationToken cancellationToken)
    {
        var orders = this.context.SupplierOrders
            .AsActive()
            .Include(x => x.Order)
            .Include(x => x.CustomerAddress)
            .Include(x => x.Order)
            .ThenInclude(x => x.Customer)
            .ThenInclude(x => x.User)
            .Where(x => x.SupplierId == supplierId);

        orders = filter.Status != null ? orders.Where(x => x.Status == filter.Status) : orders.Where(x => x.Status != OrderStatus.Finished);

        if (filter.StartDate != null)
        {
            orders = orders.Where(x => x.CreateDate >= filter.StartDate);
        }

        if (filter.EndDate != null)
        {
            orders = orders.Where(x => x.CreateDate < filter.EndDate);
        }

        orders = orders.OrderByDescending(x => x.Id);

        return await orders.ToPagedListEx(filter, cancellationToken);
    }

    public Task<SupplierOrderEntity?> GetSupplierOrder(long id, long supplierId, CancellationToken cancellationToken)
    {
        return this.context.SupplierOrders
            .AsActive()
            .Include(x => x.Order)
            .ThenInclude(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id && x.SupplierId == supplierId, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<SupplierOrderEntity>> GetCustomerSupplierOrders(long customerId, long supplierId, int limit,
        CancellationToken cancellationToken)
    {
        return await this.context.SupplierOrders
            .AsActive()
            .Include(x => x.Order)
            .ThenInclude(x => x.Customer)
            .Where(x => x.SupplierId == supplierId
                        && x.Order.CustomerId == customerId
                        && x.Status != OrderStatus.Finished
                        && x.Status != OrderStatus.Cancelled)
            .OrderByDescending(x => x.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<SupplierOrderEntity?> GetCustomerSupplierOrder(long orderId, long customerId, long supplierId,
        CancellationToken cancellationToken)
    {
        return this.context.SupplierOrders.AsActive()
            .Include(x => x.Order)
            .ThenInclude(x => x.Customer)
            .FirstOrDefaultAsync(x => x.OrderId == orderId
                                      && x.Order.CustomerId == customerId
                                      && x.SupplierId == supplierId, cancellationToken);
    }

    public async Task<IDictionary<long, int>> GetSuppliersOrdersStats(CancellationToken cancellationToken)
    {
        return await this.context.SupplierOrders
            .AsActive()
            .Where(x => x.Status == OrderStatus.Finished)
            .GroupBy(x => x.SupplierId)
            .ToDictionaryAsync(x => x.Key, x => x.Count(), cancellationToken: cancellationToken);
    }

    public async Task<Result> SetOrderStatus(long orderId, long supplierId, OrderStatus status, CancellationToken cancellationToken)
    {
        var strategy = this.context.Database.CreateExecutionStrategy();

        var transactionResult = await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await this.context.Database.BeginTransactionAsync(cancellationToken);

            var supplierOrder = await this.context.SupplierOrders.AsActive().FirstOrDefaultAsync(x => x.Id == orderId, cancellationToken: cancellationToken);

            if (supplierOrder?.SupplierId != supplierId)
            {
                return Result.Fail(CommonErrors.UnauthorizedError);
            }

            var affectedRows = await this.context.SupplierOrders
                .AsActive()
                .ExecuteUpdateAsync(x => x.SetProperty(e => e.Status, status), cancellationToken: cancellationToken);

            if (affectedRows == 0)
            {
                return Result.Fail(CommonErrors.NotFoundError);
            }

            var otherItems = await this.context.SupplierOrders
                .Where(x => x.OrderId == supplierOrder.OrderId)
                .Select(x => x.Status)
                .ToHashSetAsync(cancellationToken: cancellationToken);

            var newOrderStatus = OrderStatus.New;

            if (otherItems.Count == 1)
            {
                newOrderStatus = otherItems.First();
            }
            else
            {
                if (otherItems.Contains(OrderStatus.InProgress))
                {
                    newOrderStatus = OrderStatus.InProgress;
                }
                else if (otherItems.Contains(OrderStatus.Shipping))
                {
                    newOrderStatus = OrderStatus.Shipping;
                }
            }

            await this.context.Orders.Where(x => x.Id == supplierOrder.OrderId)
                .ExecuteUpdateAsync(x => x.SetProperty(e => e.Status, newOrderStatus), cancellationToken: cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result.Ok();
        });


        return transactionResult;
    }
}
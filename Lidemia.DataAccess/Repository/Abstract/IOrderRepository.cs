// Created on 01/09/2026 15:44 by Laserson

using FluentResults;
using Lidemia.Core.Enums;
using Lidemia.Core.Models.Dto;
using Lidemia.Core.Models.Service;
using Lidemia.DataAccess.Entities;
using Lidemia.DataAccess.Repository.Abstract.Base;
using X.PagedList;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface IOrderRepository : IRepository<OrderEntity, long>
{
    Task<IPagedList<OrderEntity>> GetCustomerOrders(long customerId, CustomerOrdersFilterModel filter, CancellationToken cancellationToken);

    Task<Result<long>> Create(long customerId, string number, CreateOrderModel model, CancellationToken cancellationToken);

    Task<OrderEntity?> GetUserProductLastOrder(long customerId, long productId, CancellationToken cancellationToken);

    Task<OrderEntity?> GetCustomerOrder(long orderId, long customerId, CancellationToken cancellationToken);

    Task<Result> SetOrderStatus(long orderId, OrderStatus status, CancellationToken cancellationToken);
}
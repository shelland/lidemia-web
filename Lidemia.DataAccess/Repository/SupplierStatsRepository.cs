// Created on 30/11/2026 13:02 by Laserson

using Lidemia.DataAccess.Repository.Abstract;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace Lidemia.DataAccess.Repository;

[ServiceDescriptor<ISupplierStatsRepository>(ServiceLifetime.Scoped)]
public class SupplierStatsRepository : ISupplierStatsRepository
{
}
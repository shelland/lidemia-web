// Created on 13/10/2026 18:54 by Laserson

using Lidemia.DataAccess.Common.Abstract;
using Lidemia.DataAccess.Entities;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface ICountryRepository : IRepository<CountryEntity, long>
{
    Task<IEnumerable<CountryEntity>> GetCountries(CancellationToken cancellationToken);
}
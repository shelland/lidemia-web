// Created on 12/01/2020 13:16 by Andrey Laserson

namespace Lidemia.DataAccess.Common.Abstract;

public interface IRepository<TModel, in TKey>
    where TModel : IDbEntity
    where TKey : notnull
{
    Task<TModel?> GetById(TKey key, CancellationToken cancellationToken);

    Task Delete(TKey key, CancellationToken cancellationToken);
}
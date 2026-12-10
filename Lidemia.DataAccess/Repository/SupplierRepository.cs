// Created on 01/09/2026 15:44 by Laserson

using FluentResults;
using Lidemia.Core.Enums;
using Lidemia.Core.Models.Misc.Meta;
using Lidemia.Core.Models.Service;
using Lidemia.DataAccess.Common.Extensions;
using Lidemia.DataAccess.Context;
using Lidemia.DataAccess.Entities;
using Lidemia.DataAccess.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace Lidemia.DataAccess.Repository;

[ServiceDescriptor<ISupplierRepository>(ServiceLifetime.Scoped)]
public class SupplierRepository : ISupplierRepository
{
    private readonly LidemiaDbContext context;

    public SupplierRepository(LidemiaDbContext context)
    {
        this.context = context;
    }

    public Task<SupplierEntity?> GetById(long key, CancellationToken cancellationToken)
    {
        return this.context.Suppliers
            .Include(x => x.User)
            .Include(x => x.Stats)
            .AsActive()
            .FirstOrDefaultAsync(x => x.Id == key, cancellationToken);
    }

    public Task Delete(long key, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<long>> Create(CreateSupplierModel model, CancellationToken cancellationToken)
    {
        var entity = new SupplierEntity
        {
            Name = model.Name,
            OrganizationType = model.OrganizationType,
            Inn = model.Inn,
            Ogrn = model.Ogrn,
            Metadata = SupplierMetadata.Default,
            User = new UserEntity
            {
                Email = model.Email,
                Password = model.HashedPassword,
                PasswordSalt = model.PasswordSalt,
                EmailNormalized = model.Email.ToLower(),
                Role = EntityType.Supplier
            }
        };

        this.context.Suppliers.Add(entity);
        await this.context.SaveChangesAsync(cancellationToken);

        return Result.Ok(entity.Id);
    }

    public async Task<SupplierEntity?> FindSupplierByUserId(long userId, CancellationToken cancellationToken)
    {
        return await this.context
            .Suppliers
            .AsActive()
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }

    public async Task<IEnumerable<SupplierEntity>> GetSuppliers(IEnumerable<long> ids, CancellationToken cancellationToken)
    {
        return await this.context.Suppliers.Include(x => x.User).AsActive().Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    public async Task<bool> UpdateLogoUrl(long supplierId, string logoUrl, CancellationToken cancellationToken)
    {
        var updatedCount = await this.context.Suppliers
            .AsActive()
            .Where(x => x.Id == supplierId)
            .ExecuteUpdateAsync(x => x
                    .SetProperty(e => e.LogoUrl, logoUrl)
                    .SetProperty(e => e.UpdateDate, DateTimeOffset.UtcNow)
                    .SetProperty(e => e.RowVersion, e => e.RowVersion + 1),
                cancellationToken: cancellationToken);

        return updatedCount > 0;
    }
}
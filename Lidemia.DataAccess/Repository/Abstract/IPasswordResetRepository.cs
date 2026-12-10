// Created on 03/09/2026 18:49 by Laserson

using Lidemia.DataAccess.Common.Abstract;
using Lidemia.DataAccess.Entities;

namespace Lidemia.DataAccess.Repository.Abstract;

public interface IPasswordResetRepository : IRepository<PasswordResetEntity, long>
{
}
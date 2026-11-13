using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;


public class RoleRepository : RepositoryBase<Role>,IRoleRepository
{
    public RoleRepository(QlpkDbContext context) : base(context) { }

    public Task<Role?> GetByCodeAsync(string code, CancellationToken ct)
    {
        return _dbSet.AsNoTracking().FirstOrDefaultAsync(r => r.Code == code, ct);
    }
}
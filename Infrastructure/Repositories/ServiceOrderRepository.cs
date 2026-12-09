using System.Security.Cryptography;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;

namespace App_QLPK.Infrastructure.Repositories;


public class ServiceOrderRepository : RepositoryBase<ServiceOrder>,IServiceOrderRepository
{
    public ServiceOrderRepository(QlpkDbContext context) : base(context){}

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
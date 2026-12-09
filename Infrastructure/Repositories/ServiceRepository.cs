using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;


public class ServiceRepository : RepositoryBase<Service>, IServiceRepository
{
    public ServiceRepository(QlpkDbContext context) : base(context){}

    public Task<bool> ExistsAsync(string name, CancellationToken ct = default)
    {
        return _context.Services.AnyAsync(s => s.Name == name, ct);
                
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }
}
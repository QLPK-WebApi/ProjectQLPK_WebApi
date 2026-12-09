using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Application.Services;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;

namespace App_QLPK.Infrastructure.Repositories;



public class ServiceResultRepository : RepositoryBase<ServiceResult>, IServiceResultRepository
{
    public ServiceResultRepository(QlpkDbContext context) : base(context){}

    public async Task<ServiceResult?> SaveAsync(ServiceResult entity, CancellationToken ct = default)
    {
        await _context.ServiceResults.AddAsync(entity,ct);
        await _context.SaveChangesAsync(ct);

        return entity;
    }
}
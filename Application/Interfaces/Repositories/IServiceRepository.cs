using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;


public interface IServiceRepository : IRepository<Service>
{
    Task<bool> ExistsAsync(string name, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
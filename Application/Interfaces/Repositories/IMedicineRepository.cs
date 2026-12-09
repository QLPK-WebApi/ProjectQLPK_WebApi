using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;


public interface IMedicineRepository : IRepository<Medicine>
{
    Task<bool> ExistsAsync(string name, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);

    Task<List<Medicine>> SearchAsync(string keyword, CancellationToken ct = default);
}
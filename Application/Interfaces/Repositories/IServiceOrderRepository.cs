using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;

public interface IServiceOrderRepository : IRepository<ServiceOrder>
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
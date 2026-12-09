using App_QLPK.Application.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;


public interface IServiceResultRepository : IRepository<ServiceResult>
{
    Task<ServiceResult?> SaveAsync(ServiceResult entity, CancellationToken ct = default);
}
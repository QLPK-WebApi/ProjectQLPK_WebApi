using App_QLPK.Application.DTO.ServiceResultDTO;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Services;


public interface IServiceResult
{
    Task<List<ServiceResultDTO>> SaveAsync(SaveServiceResultDTO dto, CancellationToken ct = default);
}
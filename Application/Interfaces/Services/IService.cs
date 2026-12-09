using App_QLPK.Application.DTO;

namespace App_QLPK.Application.Interfaces;

public interface IService
{
    Task<List<ServiceDTO>> GetAllAsync(CancellationToken ct = default);

    Task<ServiceDTO> CreateAsync (CreateServiceDTO dto, CancellationToken ct = default);
}
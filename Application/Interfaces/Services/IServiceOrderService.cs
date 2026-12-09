using App_QLPK.Application.DTO.ServiceOrdes;

namespace App_QLPK.Application.Interfaces.Services;


public interface IServiceOrderService
{
    Task<ServiceOrderDTO> GetByIdAsync(int id, CancellationToken ct = default);

    Task<List<ServiceOrderDTO>> CreateAsync(CreateServiceOrderDTO dto, CancellationToken ct = default);

    
}
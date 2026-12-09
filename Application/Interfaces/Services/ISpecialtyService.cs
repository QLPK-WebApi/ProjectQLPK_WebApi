using App_QLPK.Application.DTO;

namespace App_QLPK.Application.Interfaces.Services;


public interface ISpecialtyService
{
    Task<List<SpecialtyDTO>> GetAllAsync(CancellationToken ct = default);

    Task<SpecialtyDTO> GetByIdAsync(int id, CancellationToken ct = default);

    Task<SpecialtyDTO> CreateAsync(CreateSpeciatyDTO dto, CancellationToken ct = default);
}
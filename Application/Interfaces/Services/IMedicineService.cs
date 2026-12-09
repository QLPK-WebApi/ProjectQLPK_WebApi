using App_QLPK.Application.DTO;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Services;


public interface IMedicineService
{
    Task<List<MedicineDTO>> GetAllAsync(CancellationToken ct = default);

    Task<MedicineDTO> CreateAsync(CreateMedicineDTO dto, CancellationToken ct = default);

    Task<List<MedicineDTO>> SearchMedicineAsync(string keyword, CancellationToken ct = default);
}
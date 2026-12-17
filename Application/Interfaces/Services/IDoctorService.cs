using App_QLPK.Application.DTO;

namespace App_QLPK.Application.Interfaces.Services;

public interface IDoctorService
{
    Task<DoctorDTO> CreateAsync(CreateDoctorDTO dto, CancellationToken ct = default);

    Task<List<DoctorDTO>>GetAllAsync(CancellationToken ct = default);

    Task<List<DoctorDTO>> GetBySpecialtyAsync(int SpecialtyId, CancellationToken ct = default);

    
}
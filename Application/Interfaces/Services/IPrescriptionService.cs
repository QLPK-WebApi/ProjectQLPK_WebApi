using App_QLPK.Domain.Entities;
using App_QLPK.Application.DTO;
using App_QLPK.Application.DTO.Precriptions;
namespace App_QLPK.Application.Interfaces.Services;


public interface IPrescriptionService
{

    Task<PrescriptionDTO> CreateAsync(CreatePrescriptionDTO dto, CancellationToken ct = default);

    Task<PrescriptionDTO> GetPrescriptionById(int id, CancellationToken ct = default);

}
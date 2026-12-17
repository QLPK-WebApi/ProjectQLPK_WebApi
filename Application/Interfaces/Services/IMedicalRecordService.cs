using App_QLPK.Application.DTO.MedicalRecords;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Services;


public interface IMedicalRecordService
{
    Task<List<MedicalRecordDTO>> GetAllAsync(CancellationToken ct = default);
}
using App_QLPK.Application.DTO.MedicalRecords;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
namespace App_QLPK.Application.Services;


public class MedicalRecordService : IMedicalRecordService
{
    private readonly IMedicalRecordRepository _medicalRecorRepo;

    public MedicalRecordService(IMedicalRecordRepository medicalRecordRepo)
        => _medicalRecorRepo = medicalRecordRepo;

    public async Task<List<MedicalRecordDTO>> GetAllAsync(CancellationToken ct = default)
    {
        return await _medicalRecorRepo.GetAll()
                        .Select(x => new MedicalRecordDTO{
            Id = x.Id,
            Diagnosis = x.Diagnosis,
            Symptom = x.Symptom,
            Conclusion = x.Conclusion,
            CreatedAt = x.CreatedAt,
        }).ToListAsync(ct);
    }
}
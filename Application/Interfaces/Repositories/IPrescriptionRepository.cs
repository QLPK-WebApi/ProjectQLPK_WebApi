using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;


public interface IPrescriptionRepository : IRepository<Prescription>
{
    Task<bool> DoctorExistsAsync(int doctorId, CancellationToken ct = default);

    Task<bool> MedicalRecordExistsAsync(int medicalRecordId, CancellationToken ct = default);
    
    Task<Prescription?> GetPrescriptionByIdAsync(int id, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
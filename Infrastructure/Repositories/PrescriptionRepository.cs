using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;

public class PrecriptionRepository : RepositoryBase<Prescription>, IPrescriptionRepository
{

    public PrecriptionRepository(QlpkDbContext context) : base(context){}



    public async Task<bool> DoctorExistsAsync(int doctorId, CancellationToken ct = default)
    {
        return await _context.Doctors.AnyAsync(d => d.Id == doctorId, ct);
    }

    public async Task<Prescription?> GetPrescriptionByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Prescriptions.Include(p => p.PrescriptionDetails)
                                                .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<bool> MedicalRecordExistsAsync(int medicalRecordId, CancellationToken ct = default)
    {
        return await _context.MedicalRecords.AnyAsync(mr => mr.Id == medicalRecordId, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }

}
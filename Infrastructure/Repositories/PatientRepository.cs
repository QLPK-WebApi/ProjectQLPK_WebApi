using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;


public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
{
    public PatientRepository(QlpkDbContext context) : base(context) {}

    public async Task<Patient?> GetPatientById(int id, CancellationToken ct = default)
    {
        return await _context.Patients
                    .AsNoTracking()
                    .Include(p => p.User)
                    .Include(p => p.Appointments)
                        .ThenInclude(a => a.MedicalRecord)
                    .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Patient?> GetProfileByIdAsync(int patientId, CancellationToken ct = default)
    {
        return await _context.Patients.AsNoTracking()
                        .Include(p => p.User)
                        .FirstOrDefaultAsync(p => p.Id == patientId);
    }
}
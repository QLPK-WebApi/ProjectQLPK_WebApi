using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;

public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetProfileByIdAsync(int patientId, CancellationToken ct = default);
}
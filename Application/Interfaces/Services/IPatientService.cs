using App_QLPK.Application.DTO.Patients;

namespace App_QLPK.Application.Interfaces.Services;


public interface IPatientService
{
    Task<PatientDTO> GetByIdAsync(int id, CancellationToken ct = default);

    Task <PatientProfileDTO> GetProfileAsync(int patientId, CancellationToken ct = default);
}
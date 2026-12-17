using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.MedicalRecords;
using App_QLPK.Application.DTO.Patients;
using App_QLPK.Application.Interfaces;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepo;

    public PatientService(IPatientRepository patientRepo)
        => _patientRepo = patientRepo;
    public async Task<PatientDTO> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var patient = await _patientRepo.GetByIdAsync(id, ct);

            if(patient is null)
                throw new AppException("Bệnh nhân không tồn tại");
        
        var result = new PatientDTO
        {
            Id = patient.Id,
            PatientName = patient.User.FullName,
            Gender = patient.Gender,
            DateOfBirth = patient.DateOfBirth,
            Phone = patient.User.Phone,
            Email = patient.User.Email,
            Address = patient.User.Address,
            BloodType = patient.BloodType,

            MedicalRecords = patient.Appointments
                            .Where(a => a.MedicalRecord != null)
                            .OrderByDescending(a => a.AppointmentTime)
                            .Select(a => new MedicalRecordDTO
                            {
                                Id = a.MedicalRecord.Id,
                                Diagnosis = a.MedicalRecord.Diagnosis,
                                Symptom = a.MedicalRecord.Symptom,
                                Conclusion = a.MedicalRecord.Conclusion,
                                CreatedAt = a.CreatedAt
                            }).ToList()
        };

        return result;


    }

    public async Task<PatientProfileDTO> GetProfileAsync(int patientId, CancellationToken ct = default)
    {
        var patient = await _patientRepo.GetProfileByIdAsync(patientId, ct);

        if (patient is null)
            throw new AppException("Không tìm thấy hồ sơ bệnh nhân.");
        
        var result = new PatientProfileDTO
        {
            PatientId = patient.Id,
            FullName = patient.User.FullName,
            Gender = patient.Gender,
            DayOfBirth = patient.DateOfBirth,
            Phone = patient.User.Phone ?? string.Empty,
            Email = patient.User.Email,
            Address = patient.User.Address
        };

        return result;
    }
}
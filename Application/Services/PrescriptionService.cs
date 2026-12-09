using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.Precriptions;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _preRepo;

    public PrescriptionService(IPrescriptionRepository preRepo)
        => _preRepo = preRepo;

    public async Task<PrescriptionDTO> CreateAsync(CreatePrescriptionDTO dto, CancellationToken ct = default)
    {
        if (!await _preRepo.MedicalRecordExistsAsync(dto.MedicalRecordId, ct))
            throw new AppException("Hồ sơ bệnh án chưa có.");
        
        if (!await _preRepo.DoctorExistsAsync(dto.DoctorId, ct))
            throw new AppException("Không tìm thấy bác sĩ nào thăm khám.");

        var entity = new Prescription
        {
            MedicalRecordId = dto.MedicalRecordId,
            DoctorId = dto.DoctorId,
            Notes = dto.Notes,
            Status = Domain.Enums.PrescriptionStatus.Prescribed,
            CreatedAt = DateTime.UtcNow,

            PrescriptionDetails = dto.Medicines.Select(m => new PrescriptionDetail
            {
                MedicineId = m.MedicineId,
                PrescriptionId = m.PrecriptionId,
                Dosage = m.Dosage,
                Duration = m.Duration,
                Instructions = m.Instructions,
                CreatedAt = DateTime.UtcNow
            }).ToList()
        };

        await _preRepo.AddAsync(entity);
        await _preRepo.SaveChangesAsync(ct);

        var created = await _preRepo.GetByIdAsync(entity.Id, ct);


        if (created == null)
            throw new AppException("Không tìm thấy đơn thuốc vừa tạo.");
        return new PrescriptionDTO
        {
            Id = created.Id,
            MedicalRecordId = created.MedicalRecordId,
            DoctorId = created.DoctorId,
            Notes = created.Notes,
            Status = created.Status,

            Medicines = created.PrescriptionDetails.Select(m => new PrescriptionDetailDTO
            {
                Id = m.Id,
                PrescriptionId = m.PrescriptionId,
                MedicineId = m.MedicineId,
                Dosage = m.Dosage,
                Duration = m.Duration,
                Instructions = m.Instructions,
                Quantity = m.Quantity,
                CreatedAt = m.CreatedAt
            }).ToList()
        };





    }

    public async Task<PrescriptionDTO> GetPrescriptionById(int id, CancellationToken ct = default)
    {
        var pre = await _preRepo.GetPrescriptionByIdAsync(id, ct);

        if (pre == null)
            throw new AppException("Không tìm thấy đơn thuốc.");

        return new PrescriptionDTO
        {
            Id = pre.Id,
            MedicalRecordId = pre.MedicalRecordId,
            DoctorId = pre.DoctorId,
            Notes = pre.Notes,
            Status = pre.Status,


            Medicines = pre.PrescriptionDetails.Select(x => new PrescriptionDetailDTO
            {
                Id = x.Id,
                PrescriptionId = x.PrescriptionId,
                MedicineId = x.MedicineId,
                MedicineName = x.Medicine.Name,
                Dosage = x.Dosage,
                Duration = x.Duration,
                Instructions = x.Instructions,
                Quantity = x.Quantity,

            }).ToList()
        };
    }

    
}
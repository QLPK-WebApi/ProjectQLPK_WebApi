using App_QLPK.Domain.Entities;
using App_QLPK.Domain.Enums;

namespace App_QLPK.Application.DTO.Precriptions;

public class PrescriptionDTO
{
    public int Id {get;set;}
    public int MedicalRecordId{get;set;}

    public int DoctorId {get;set;}

    public string? Notes {get;set;}

    public PrescriptionStatus Status {get;set;}

    public List<PrescriptionDetailDTO> Medicines {get;set;} = new();

}

public class PrescriptionDetailDTO
{
    public int Id{get;set;}

    public int PrescriptionId {get;set;}

    public int MedicineId{get;set;}
    public string? MedicineName {get;set;}

    public string Dosage {get;set;} = string.Empty;

    public string? Duration{get;set;}  // dùng trong bn ngày

    public string? Instructions {get;set;} // hướng dẫn sd

    public int Quantity {get;set;}

    public DateTime CreatedAt {get;set;}
}
using System.ComponentModel.DataAnnotations;
using App_QLPK.Domain.Enums;

namespace App_QLPK.Application.DTO.Precriptions;


public class CreatePrescriptionDTO
{
    [Required]
    public int MedicalRecordId {get;set;}

    [Required]
    public int DoctorId {get;set;}

    [MaxLength(255)]
    public string? Notes { get; set; }

    public List<CreatePrescriptionDetailDTO> Medicines {get;set;} = new();

}

public class CreatePrescriptionDetailDTO
{
    public int PrecriptionId {get;set;}
    public int MedicineId {get;set;}

    public int Quantity {get;set;}

    public string Dosage {get;set;} = string.Empty;

    public string? Duration {get;set;}

    public string? Instructions {get;set;}
}
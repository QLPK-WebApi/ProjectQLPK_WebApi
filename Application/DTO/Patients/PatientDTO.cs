using App_QLPK.Application.DTO.MedicalRecords;

namespace App_QLPK.Application.DTO.Patients;

public class PatientDTO
{
    public int Id { get; set; }

    public string PatientName { get; set; } = string.Empty;
    public string? Gender { get; set; } 
    public DateTime DateOfBirth { get; set; }

    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public string? BloodType { get; set; }
    public string? Allergy { get; set; }
    public List<MedicalRecordDTO> MedicalRecords { get; set; } = new();
    public string? ChronicDisease { get; set; }

    public DateTime CreatedAt { get; set; }


}
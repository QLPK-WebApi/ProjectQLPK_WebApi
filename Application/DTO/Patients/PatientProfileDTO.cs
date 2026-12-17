namespace App_QLPK.Application.DTO.Patients;


public class PatientProfileDTO
{
    public int PatientId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? Gender {get;set;}
    public DateTime DayOfBirth { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? Email { get; set; }
}
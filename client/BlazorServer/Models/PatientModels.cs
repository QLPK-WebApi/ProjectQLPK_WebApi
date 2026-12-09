namespace BlazorServer.Models;


public class PatientModel
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = "";

    public string FullName { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string Phone { get; set; } = "";

    public string? BloodType { get; set; } = "";
    public string? Allergy { get; set; } = "";

    public string? MedicalHistory { get; set; }
    public string? ChronicDisease { get; set; }
}


// lưu cảnh báo dị ứng của bệnh nhân
public class PatientAllergiesModel
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string AllergyName { get; set; } = string.Empty;
}



public class RegisterModel
{
    public string Username {get;set;} = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string Password { get; set; } = "";
    // public string OTP { get; set; } = "";
}


public class PatientProfileModel
{
    public int PatientId { get; set; }
    public string PatientCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateTime DayOfBirth { get; set; }
    
    public string Address { get; set; } = "";
    public string Email { get; set; } = "";
}


public class UpdatePatientProfileModel
{
    public string Address {get;set;} = string.Empty;

    public string Email {get;set;} = string.Empty;
}

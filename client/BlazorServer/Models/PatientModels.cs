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


public class RegisterModel
{
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
    public string Password { get; set; } = "";
    public string OTP { get; set; } = "";
}

public class LoginModel
{
    public string Phone { get; set; } = "";
    public string Password { get; set; } = "";
}


public class PatientProfileModel
{
    public int PatientId { get; set; }
    public string PatientCode { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Gender { get; set; } = "";
    public int Age { get; set; }
    public string Address { get; set; } = "";
    public string Email { get; set; } = "";
}

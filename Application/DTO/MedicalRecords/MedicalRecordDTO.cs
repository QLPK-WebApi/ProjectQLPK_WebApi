namespace App_QLPK.Application.DTO.MedicalRecords;


public class MedicalRecordDTO
{
    public int Id {get;set;}

    public string? Diagnosis {get;set;}
    public string? Symptom {get;set;}
    public string? Conclusion {get;set;}

    public DateTime CreatedAt {get;set;}

}
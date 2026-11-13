using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;

namespace BlazorServer.Models;

public class MedicalRecordModel
{
    public int Id {get;set;}
    public int PatientId {get;set;}

    public string PatientName {get;set;} = "";

    public DateTime ExaminationDate {get;set;}

    public string Reason {get;set;} = "";
    public string Symptoms {get;set;} = "";
    public string Diagnosis {get;set;} = "";
    public string Conclusion {get;set;} = "";

    public string DoctorName {get;set;} = "";

}


public class CreateMedicalRecordModel
{
    [Parameter]
    public int PatientId {get;set;}
    

    [Required(ErrorMessage ="Cannot be blank!")]
    public string Reason {get;set;} = "";


    public string Symptoms {get;set;} = "";
    public string Diagnosis {get;set;} = "";
    public string Conclusion {get;set;} = "";

}

public class MedicalVisit // lượt khám
{
    public int Id {get;set;}
    public DateTime VisitDate {get;set;}
    public string Diagnosis {get;set;} = "";
    public string DoctorName {get;set;} = "";
    public string Reason {get;set;} = "";

    public string Conclusion {get;set;} = "";
    public List<PrescriptionDetailModel> PrescriptionDetails {get;set;} = new();
    public List<TestResultModel> TestResults {get;set;} = new();
}
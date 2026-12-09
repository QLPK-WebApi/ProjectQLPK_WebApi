namespace BlazorServer.Models;

public class PrescriptionModel
{
    public int Id {get;set;}
    public string Code {get;set;} = "";

    public int PatientId {get; set;}
    public string PatientName {get;set;} = "";

    public int DoctorId {get;set;}
    public string DoctorName {get;set;} = "";

    public DateTime PrecriptionDate {get;set;} = DateTime.Now;

    public List<PrescriptionDetailModel> Details {get;set;} = new();

    public string Status {get;set;} = "Draft";

}

public class PrescriptionDetailModel
{
    public int Id {get;set;}
    public int MedicineId {get;set;}

    public string MedicineName {get;set;} = "";
    public string Dosage {get;set;} = "";
    public int Quantity {get;set;}
    public string Instruction {get;set;} = "";

}

public class CreatePrescriptionModel
{
    public int PatientId {get;set;}

    public List<int> MedicineIds {get;set;} = new();

    public DateTime CreatedAt {get;set;}
}


public class SavePrescriptionModel
{
    public int MedicalRecordId {get;set;}

    public List<PrescriptionDetailModel> Medicines {get; set;} = new();
}
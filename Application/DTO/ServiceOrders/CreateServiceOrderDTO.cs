namespace App_QLPK.Application.DTO.ServiceOrdes;


public class CreateServiceOrderDTO
{
    public int MedicalRecordId {get;set;}

    public List<int> ServiceIds {get;set;} = new();
}
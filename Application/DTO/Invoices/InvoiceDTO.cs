using App_QLPK.Domain.Enums;

namespace App_QLPK.Application.DTO;


public class InvoiceDTO
{
    public int Id {get;set;}

    public string InvoiceNumber {get;set;} = string.Empty;
    public int PatientId {get;set;}
    public int AppointmentId {get;set;}
    
    public decimal TotalPrice {get;set;}
    public InvoiceStatus Status {get;set;}

    public DateTime CreatedAt {get;set;}

}


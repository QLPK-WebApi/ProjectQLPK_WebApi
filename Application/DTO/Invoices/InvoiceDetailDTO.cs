namespace App_QLPK.Application.DTO;


public class InvoiceDetailDTO
{
    public int Id {get;set;}
    public string InvoiceNumber {get;set;} = "";
    public string PatientName {get;set;} = "";
    
    public decimal TotalPrice {get;set;}
    public DateTime CreatedAt {get;set;}
}
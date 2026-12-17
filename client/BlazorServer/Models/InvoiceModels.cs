using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models;

public class InvoiceModel
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public string PatientName { get; set; } = "";
    public InvoiceStatus Status {get;set;} = InvoiceStatus.Unpaid;

    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum InvoiceStatus
{
    Unpaid,
    Paid,
    Cancelled,
}




public class CreateInvoiceModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "PatientId phải > 0")]
    public int PatientId {get;set;}



    [Required(ErrorMessage = "Vui lòng nhập tên bệnh nhân!")]
    public string PatientName {get;set;} = string.Empty;

    

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "AppointmentId phải > 0")]
    public int AppointmentId {get;set;}



    [Required(ErrorMessage = "Vui lòng nhập thời gian khám bệnh!")]
    public DateTime AppointmentTime {get;set;}
    
    
}


public class InvoiceDetailModel
{
    public int Id {get;set;}
    public int InvoiceId {get;set;}

    public string ServiceName {get;set;} = "";
    public decimal Price {get;set;}
    public int Quantity {get;set;} = 1;
    public decimal Total => Price * Quantity;
}


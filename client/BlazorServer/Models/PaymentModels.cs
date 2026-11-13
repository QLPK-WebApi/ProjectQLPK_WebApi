namespace BlazorServer.Models;

public class PaymentModel
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string PaymentUrl {get;set;} = "";
    public string PaymentMethod { get; set; } = "";
    public decimal Amount { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string Status { get; set; } = "";
}

public class CreatePaymentModel
{
    public int InvoiceId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime PaymentTime { get; set; }
}
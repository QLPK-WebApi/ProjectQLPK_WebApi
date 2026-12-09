namespace App_QLPK.Application.DTO.ServiceOrdes;

public class ServiceOrderDTO
{
    public int Id { get; set; }

    public int MedicalRecordId { get; set; }

    public int ServiceId { get; set; }

    public string? Status { get; set; }

    public decimal UnitPrice { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}

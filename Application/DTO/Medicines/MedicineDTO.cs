namespace App_QLPK.Application.DTO;


public class MedicineDTO
{
    public int Id { get; set; }

    public string MedicineName { get; set; } = string.Empty;
    public string MedicineCode { get; set; } = string.Empty;
    public int Quantity {get;set;} 
    public string? Description {get;set;}
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public DateTime CreatedAt { get; set; }
}
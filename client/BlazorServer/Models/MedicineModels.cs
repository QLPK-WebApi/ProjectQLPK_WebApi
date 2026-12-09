namespace BlazorServer.Models;

public class MedicineModel
{
    public int Id { get; set; }
    public string MedicineCode { get; set; } = "";
    public string MedicineName { get; set; } = "";
    public decimal Price { get; set; }
    public string Unit { get; set; } = "";
    public int Stock { get; set; }
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class CreateMedicinceModel
{
    public string MedicineName { get; set; } = "";
    public decimal Price { get; set; }
    public string? Description { get; set; }

}


// Cảnh báo tồn kho
public class LowStockMedicineModel
{
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int MinStock { get; set; }
}
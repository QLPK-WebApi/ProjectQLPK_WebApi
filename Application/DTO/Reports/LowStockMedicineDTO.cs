namespace App_QLPK.Application.DTO.Reports;


public class LowStockMedicineDTO
{
    public string MedicineName {get;set;} = string.Empty;

    public int Quantity {get;set;}

    public int MinStock {get;set;}
}
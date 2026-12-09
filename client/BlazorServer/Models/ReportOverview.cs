namespace BlazorServer.Models;

public class ReportOverviewModel
{
    public decimal TotalRevenue {get;set;}
    public int TotalAppointments {get;set;}
    public int NewPatient {get;set;}

    public List<MonthlyReportModel> RevenueByMonth {get;set;} = new();
    public List<MonthlyReportModel> AppointmentByMonth {get;set;} = new();
    public List<LowStockMedicineModel> LowStockMedicines {get;set;} = new(); 
}


public class MonthlyReportModel
{
    public string Label {get;set;} = string.Empty;

    public decimal Value {get;set;}
}


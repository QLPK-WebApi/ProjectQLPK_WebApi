namespace App_QLPK.Application.DTO.Reports;

public class ReportOverviewDTO
{
    public decimal TotalRevenue {get;set;}

    public int TotalAppointments {get;set;}

    public int NewPatient {get;set;}

    public List<MonthlyReportDTO> RevenueByMonth {get;set;} = new();

    public List<MonthlyReportDTO> AppointmentByMonth {get;set;} = new();

    public List<LowStockMedicineDTO> LowStockMedicines {get;set;} = new();
}
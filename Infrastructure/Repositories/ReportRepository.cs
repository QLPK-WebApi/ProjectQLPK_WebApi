using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.Reports;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;


public class ReportRepository : IReportRepository
{
    private readonly QlpkDbContext _context;

    public ReportRepository(QlpkDbContext context)
        => _context = context;

    public async Task<ReportOverviewDTO> GetOverviewAsync(string period, DateTime fromDate, DateTime toDate,  CancellationToken ct = default)
    {
        var start = fromDate.Date;
        var endExclusive = toDate.Date.AddDays(1);//lấy ngày kết thúc đưa thời gian về 00:00:00 rồi cộng thêm 1 ngày.

        var invoiceQuery =  _context.Invoices
                            .AsNoTracking()
                            .Where(i => i.Status == Domain.Enums.InvoiceStatus.Paid 
                                            && i.CreatedAt >= start 
                                            && i.CreatedAt < endExclusive);
        var totalRevenue = await invoiceQuery
                                .SumAsync(i => (decimal?)i.TotalPrice, ct) ?? 0 ;



        var appointmentQuery = _context.Appointments
                                .AsNoTracking()
                                .Where(a => a.Status == Domain.Enums.AppointmentStatus.Completed 
                                            && a.AppointmentTime >= start 
                                            && a.AppointmentTime < endExclusive);
        var totalAppointments = await appointmentQuery
                                .CountAsync(ct);


        var patientQuery = _context.Patients
                            .AsNoTracking()
                            .Where(p => p.CreatedAt >= start 
                                    && p.CreatedAt < endExclusive);
        var newPatient = await patientQuery.CountAsync(ct);


        return new ReportOverviewDTO
        {
            TotalRevenue = totalRevenue,
            TotalAppointments = totalAppointments,
            NewPatient = newPatient
        };
    }

    
}
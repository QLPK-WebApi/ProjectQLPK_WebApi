using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.Reports;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;

namespace App_QLPK.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepo;
    public ReportService(IReportRepository reportRepo)
        => _reportRepo = reportRepo;



    public async Task<ReportOverviewDTO> GetOverviewAsync(string period, DateTime fromDate, DateTime toDate,  CancellationToken ct = default)
    {
        if (fromDate.Date > toDate.Date)
            throw new AppException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        
        var result = await _reportRepo.GetOverviewAsync(period, fromDate, toDate, ct);

        return result;

        
    }
}
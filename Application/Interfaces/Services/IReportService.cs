using App_QLPK.Application.DTO.Reports;

namespace App_QLPK.Application.Interfaces.Services;


public interface IReportService
{
    Task<ReportOverviewDTO> GetOverviewAsync(
        string period,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken ct = default
    );
}
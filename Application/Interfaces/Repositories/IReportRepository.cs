using App_QLPK.Application.DTO.Reports;

namespace App_QLPK.Application.Interfaces.Repositories;



public interface IReportRepository
{
    Task<ReportOverviewDTO> GetOverviewAsync(
        string period,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken ct = default
    );
}
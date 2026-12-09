
using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Admin;

public partial class Reports
{
    [Inject] private ReportApiClient Api {get;set;} = default!;

    private ReportOverviewModel _report = new();
    private string _period = "Tháng";
    private int? _branchId = null;


    private DateTime _fromDate = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime _toDate = DateTime.Today;

    private bool _isLoading;
    private string? _error;

    protected override async Task OnInitializedAsync()
    {
       await LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        try
        {
            _isLoading = true;
            _error = null;

            _report = await Api.GetOverviewAsync(_period, _fromDate, _toDate, _branchId) ?? new ReportOverviewModel();
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không thể tải dữ liệu.";}

        finally {_isLoading = false;}
        
    }

    

    // Code xử lý cho phần bộ lọc
    private async Task OnPeriodChanged(string value)
    {
        _period = value;

        var today = DateTime.Today;

        switch (_period)
        {
            case "Tuần":
                var diff = ((int)today.DayOfWeek + 6) % 7;
                _fromDate = today.AddDays(-diff);
                _toDate = today;
                break;
            
            case "Tháng":
                _fromDate = new DateTime(today.Year, today.Month, 1);
                _toDate = today;
                break;
            
            case "Quý":
                var quarter = (today.Month - 1) / 3;  
                var month = quarter * 3 + 1;

                _fromDate = new DateTime(today.Year, month, 1);
                _toDate = today;
                break;

            case "Năm":
                _fromDate = new DateTime(today.Year, 1, 1);
                _toDate = today;
                break;
        }       

        await LoadReportAsync();
    
    }


    private async Task OnBranchChanged(int? value)
    {
        _branchId = value;
        await LoadReportAsync();
    }
    



    //biểu đồ cột Doanh thu
    private string[] RevenueLabels =>
        _report.RevenueByMonth
            .Select(x => x.Label)
            .ToArray();


    private List<ChartSeries<double>> RevenueSeries =>
        new()
        {
            new ChartSeries<double>
            {
                Name = "Doanh thu",
                Data = _report.RevenueByMonth
                        .Select(x => (double)x.Value)
                        .ToArray()
            }
        };




    //biểu đồ cột lượt khám
    private string[] AppointmentLabels =>
        _report.AppointmentByMonth
                .Select(x => x.Label)
                .ToArray();
    
    private List<ChartSeries<int>> AppointmentSeries =>
     new()
     {
         new ChartSeries<int>
         {
             Name = "Lượt khám",
             Data = _report.AppointmentByMonth
                    .Select(x => (int)x.Value)
                    .ToArray()
         }
     };
}
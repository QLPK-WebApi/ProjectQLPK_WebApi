
using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorServer.Pages.Admin;

public partial class Reports
{
    [Inject] private InvoiceApiClient Api {get;set;} = default!;
    [Inject] private AppointmentApiClient AppointmentApi {get;set;} = default!;



    private string _period = "Tháng";
    private string _branch = "Tất cả chi nhánh";

    private List<InvoiceModel> _invoices = new();
    private List<AppointmentModel> _appoitments = new();

    private bool _isLoading;
    private string? _error;
    protected override async Task OnInitializedAsync()
    {
        try
        {
            _invoices = await Api.GetInvoicesAsync();

            _appoitments = await AppointmentApi.GetAppointmentAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API."; }

        finally { _isLoading = false; }
    }

    //-- Tổng doanh thu tháng --
    private decimal TotalRevenue => _invoices
                                        .Where(i => !i.IsPaid && i.CreatedAt.Month == DateTime.Today.Month && i.CreatedAt.Year == DateTime.Today.Year)
                                        .Sum(i => i.TotalPrice);
    
    // -- Tổng lượt khám tháng ---
    private int TotalAppointments => _appoitments
                                        .Count(a => a.AppointmentTime.Month == DateTime.Today.Month && a.AppointmentTime.Year == DateTime.Today.Year && a.Status == "Completed");
}
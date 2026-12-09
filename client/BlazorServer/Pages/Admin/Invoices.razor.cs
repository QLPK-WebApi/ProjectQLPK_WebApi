using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorServer.Pages.Admin;

public partial class Invoices
{
    [Inject] private InvoiceApiClient Api {get;set;} = default!;

    private decimal TodayRevenue => _invoices
                                        .Where(i => i.Status == InvoiceStatus.Paid && i.CreatedAt.Date == DateTime.Today)
                                        .Sum(i => i.TotalPrice);
    private decimal UnpaidAmount => _invoices
                                        .Where(i => i.Status == InvoiceStatus.Unpaid)
                                        .Sum(i => i.TotalPrice);

    protected override async Task OnInitializedAsync()
        => await LoadAsync();


    private async Task LoadAsync()
    {
        try
        {
            _isLoading = true;
            _error = null;

            _invoices = await Api.GetInvoicesAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới Api."; }

        finally { _isLoading = false; }

    }


    private List<InvoiceModel> _invoices = new();

    private bool _isLoading;
    private string? _error;
    private bool _showCreateDialog;
    private void OpenCreate() => _showCreateDialog = true;
    private async Task OnCreated()
    {
        _showCreateDialog = false;
        await LoadAsync();
    }


    private async Task ConfirmPayment(int id)
    {
        _isLoading = true;
        _error = null;

        try
        {
            await Api.ConfirmPaymentAsync(id);
            await LoadAsync();
        }
        catch (ApiException ex) {_error = ex.Message;}

        catch { _error = "Không kết nối được tới API.";}

        finally { _isLoading = false ;}
    }

    private async Task ViewInvoice(int id)
    {
        _isLoading = true;
        _error  = null;

        try
        {
            await Api.GetInvoiceDetailAsync(id);
            
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không kết nối được tới API.";}

        finally {_isLoading = false;}
    }
}
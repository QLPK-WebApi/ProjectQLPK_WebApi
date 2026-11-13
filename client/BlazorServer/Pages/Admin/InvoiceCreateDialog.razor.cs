
using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Admin;

public partial class InvoiceCreateDialog
{
    [Inject] private InvoiceApiClient Api {get;set;} = default!;



    private string? _error;
    private bool _saving;
    private CreateInvoiceModel _model = new();

    [Parameter] public EventCallback OnSaved { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }

    private async Task SaveAsync()
    {
        _error = null;
        _saving = true;
        try
        {
            await Api.CreateAsync(_model);
            await _dialogRef.CloseAsync();
            await OnSaved.InvokeAsync();
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới API."; }
        finally { _saving = false; }
    }

    private async Task CancelAsync()
    {
        await _dialogRef.CloseAsync();
        await OnCancel.InvokeAsync();
    }

    private MudDialog _dialogRef = default!;
    private DialogOptions _dialogOptions = new DialogOptions()
    {
        BackdropClick = false,
        CloseOnEscapeKey = false,
        MaxWidth = MaxWidth.Small,
        FullWidth = true
    };
}

using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Appointments;

public partial class AppointmentCreateDialog
{
    [Inject] private AppointmentApiClient Api {get;set;} = default!;

    private string? _error;
    private bool _saving;
    private readonly CreateAppointmentModel _model = new();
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
        catch { _error = "Không kết nối được tới Api."; }
        finally { _saving = false; }
    }

    private async Task CancelAsync()
    {
        await _dialogRef.CloseAsync();
        await OnCancel.InvokeAsync();
    }



    private MudDialog _dialogRef = default!;
    private DialogOptions _dialogOptions = new()
    {
        BackdropClick = false, // prevent losing the dialog when click outside the form(không cho đóng dialog khi click ngoài form)

        CloseOnEscapeKey = false, // prevent losing the dialog when press "Esc"(không cho đóng dialog khi nhấn Esc)

        MaxWidth = MaxWidth.Small, // small dialog size (kích thước dialog nhỏ)

        FullWidth = true // make the dialog full width within MaxWidth.Small(dialog hiển thị toàn chiều rộng trong giới hạn MaxWidth.Small)
    };

}







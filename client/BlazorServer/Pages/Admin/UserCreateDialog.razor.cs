using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Admin;


public partial class UserCreateDialog
{
    [Inject] private UserApiClient Api {get;set;} = default!;

    private readonly DialogOptions _dialogOptions = new()
    {
        BackdropClick = false,
        CloseOnEscapeKey = true,
        MaxWidth = MaxWidth.ExtraSmall,
        FullWidth = true
    };

    private string? _error;
    private bool _saving;
    [Parameter] public EventCallback OnSaved {get;set;}
    [Parameter] public EventCallback OnCancel {get;set;}
    private readonly CreateUserModel _model = new();
    private MudDialog _dialogRef = default!;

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
        catch (ApiException ex) { _error = ex.Message;}
        catch {_error = "Không kết nối được tới Api.";}
        finally {_saving = false;}
    }

    private async Task CancelAsync()
    {
        await _dialogRef.CloseAsync();
        await OnCancel.InvokeAsync();
    }
}
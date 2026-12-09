using System.Net.Sockets;
using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Patient;

public partial class Account
{
    [Inject] private PatientApiClient patientApi {get;set;} = default!;

    [Inject] private AuthApiClient authApi {get;set;} = default!;

    [Inject] private NavigationManager Navigation {get;set;} = default!;

    private RegisterModel Register = new();

    private LoginRequest _Login = new();

    private PatientProfileModel Profile = new();

    private bool _showPassword;
    private string? _error;
    private bool _saving;
    private bool _loading;
    private bool _isLoggedIn; // trạng thái đăng nhập
    private string Message = "";
    private Severity MessageSeverity = Severity.Info;



    protected override async Task OnInitializedAsync()
    {
        // Khởi tạo dữ liệu màn hình.

        try
        {
            _error = null;
            _loading = true;

            Profile = await patientApi.GetProfileAsync();
            
        }
        catch (ApiException ex) { _isLoggedIn = false; _error = ex.Message;}
        catch {_error = "Không kết nối được tới API.";}

        finally {_loading = false;}

    }

    private void TogglePassword()
    {
        _showPassword = !_showPassword;
    }

    // private async Task SendOTP()
    // {
    //     if (string.IsNullOrWhiteSpace(Register.Phone))
    //     {
    //         ShowMessage("Vui lòng nhập số điện thoại.", Severity.Warning);
    //     }

    //     try
    //     {
    //         _loading = true;

    //         await authApi.SendOTPAsync(Register.Phone);

    //         ShowMessage("Mã OTP được gửi đến số điện thoại. ", Severity.Success);
    //     }
    //     catch (ApiException ex)
    //     {
    //         ShowMessage(ex.Message, Severity.Error);
    //     }
    //     catch {ShowMessage("Không thể gửi OTP.Vui lòng thử lại.", Severity.Warning);}
        
    //     finally {_loading = false;}
    // }

    private async Task RegisterAccount()
    {
        if (string.IsNullOrWhiteSpace(Register.FullName) || string.IsNullOrWhiteSpace(Register.Phone) || string.IsNullOrWhiteSpace(Register.Password) || Register.DateOfBirth == null )
        {
            ShowMessage("Vui lòng nhập đầy đủ thông tin đăng ký.", Severity.Warning);
            return;
        }

        if (Register.Password.Length < 6)
        {
            ShowMessage("Mật khẩu phải có ít nhất 6 ký tự.", Severity.Warning);
            return;
        }


        try
        {
            _loading = true;

            await authApi.RegisterAsync(Register);

            ShowMessage("Đăng ký thành công!", Severity.Success);

            Register = new RegisterModel();
        }
        catch (ApiException ex)
        {
            ShowMessage(ex.Message, Severity.Error);
        }
        catch
        {
            ShowMessage("Đăng ký thất bại. Vui lòng thử lại.", Severity.Warning);
        }

        finally
        {
            _loading = false;
        }

        
    }

    private async Task LoginAccount()
    {
        if (string.IsNullOrWhiteSpace(_Login.Username) || string.IsNullOrWhiteSpace(_Login.Password))
        {
            ShowMessage("Vui lòng nhập username và mật khẩu.", Severity.Warning);
            return;
        }

        try
        {
            _loading = true;

            var request = new LoginRequest
            {
                Username = _Login.Username,
                Password = _Login.Password
            };
            
            await authApi.LoginAsync(request);

            Profile = await patientApi.GetProfileAsync();

            _isLoggedIn = true;

            ShowMessage("Đăng nhập thành công!", Severity.Success);

            Navigation.NavigateTo("/patient/booking");
        }
        catch (ApiException ex)
        {
            ShowMessage(ex.Message, Severity.Error);
        }

        finally {_loading = false;}
    }

    private async Task SaveProfile()
    {
        if (string.IsNullOrWhiteSpace(Profile.Address))
        {
            ShowMessage("Vui lòng nhập địa chỉ liên hệ.", Severity.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(Profile.Email))
        {
            ShowMessage("Vui lòng nhập email.", Severity.Warning);
            return;
        }


        try
        {
            _loading = true;

            var model = new UpdatePatientProfileModel
            {
                Address = Profile.Address,
                Email = Profile.Email
            };

            await patientApi.UpdateProfileAsync(model);

            ShowMessage ("Cập nhật hồ sơ thành công!", Severity.Success);
        }
        catch (ApiException ex)
        {
            ShowMessage(ex.Message, Severity.Error);
        }

        finally { _loading = false ;}
        
    }

    private void ShowMessage(string message, Severity severity)
    {
        Message = message;
        MessageSeverity = severity;
    }

    private void ClearMessage()
        => Message = "";
}
using BlazorServer.Models;
using MudBlazor;

namespace BlazorServer.Pages.Patient;

public partial class Account
{
    private RegisterModel Register = new();

    private LoginModel _Login = new();
    private PatientProfileModel Profile = new();

    private bool _showPassword;

    private string Message = "";
    private Severity MessageSeverity = Severity.Info;



    protected override void OnInitialized()
    {
        // Khởi tạo dữ liệu màn hình.

        Profile = new PatientProfileModel
        {
            PatientId = 1,
            PatientCode = "BN-001",
            FullName = "Nguyễn Thị Lan",
            Gender = "Nữ",
            Age = 34,
            Address = "123 Nguyễn Trãi, Quận 5, TP.Hồ Chí Minh",
            Email = "lan.nguyen@gmail.com"
        };


    }

    private void TogglePassword()
    {
        _showPassword = !_showPassword;
    }

    private void SendOTP()
    {
        if (string.IsNullOrWhiteSpace(Register.Phone))
        {
            ShowMessage("Vui lòng nhập số điện thoại.", Severity.Warning);
        }

        ShowMessage("Gửi OTP thành công. Mã OTP thử nghiệm là 123456.", Severity.Success);
    }

    private void RegisterAccount()
    {
        if (string.IsNullOrWhiteSpace(Register.FullName) || string.IsNullOrWhiteSpace(Register.Phone) || string.IsNullOrWhiteSpace(Register.Password) || Register.DateOfBirth == null)
        {
            ShowMessage("Vui lòng nhập đầy đủ thông tin đăng ký.", Severity.Warning);
            return;
        }

        if (Register.Password.Length < 6)
        {
            ShowMessage("Mật khẩu phải có ít nhất 6 ký tự.", Severity.Warning);
            return;
        }

        if (Register.OTP != "123456")
        {
            ShowMessage("Mã OTP không chính xác.", Severity.Error);
            return;
        }

        ShowMessage("Đăng ký thành công!", Severity.Success);
    }

    private void LoginAccount()
    {
        if (string.IsNullOrWhiteSpace(_Login.Phone) || string.IsNullOrWhiteSpace(_Login.Password))
        {
            ShowMessage("Vui lòng nhập số điện thoại và mật khẩu.", Severity.Warning);
            return;
        }

        if (_Login.Phone == "0933486486" && _Login.Password == "123456")
        {
            ShowMessage("Đăng nhập thành công!", Severity.Success);
        }
        else
        {
            ShowMessage("Số điện thoại hoặc mật khẩu không chính xác.", Severity.Error);
        }
    }

    private void SaveProfile()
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

        ShowMessage("Lưu hồ sơ thành công!", Severity.Success);
    }

    private void ShowMessage(string message, Severity severity)
    {
        Message = message;
        MessageSeverity = severity;
    }

    private void ClearMessage()
        => Message = "";
}
using BlazorServer.Models;
using MudBlazor;

namespace BlazorServer.Pages.Patient;


public partial class Booking
{
    private int? selectedSpecialty;
    private int? selectedDoctor;
    private DateTime? selectedDate = DateTime.Today;
    private string? selectedTime;
    private string reason = "";

    private List<SpecialtyModel> _specialties = new()
    {
        new() {Id = 1, Name = "Nội tổng quát"},

        new() {Id = 2, Name = "Nhi khoa"},

        new() {Id = 3, Name = "Răng hàm mặt"},

        new() {Id = 4, Name = "Tai mũi họng"}
    };

    private List<DoctorModel> _doctors = new()
    {
        new() {Id = 1, Name = "BS Nguyễn Văn Hoàng", SpecialtyName = "Nội tổng quát" },

        new() {Id = 2, Name = "BS Trần Thu Hà", SpecialtyName = "Tai mũi họng"},

        new() {Id = 3, Name = "BS Lê Quang Duy", SpecialtyName = "Nhi khoa"}
    };


    // Danh sách khung giờ
    private List<AvailableSlotModel> _slot = new()
    {
        new() {Time = "9:00", IsAvailabel = true},
        new() {Time = "10:00", IsAvailabel = true},
        new() {Time = "11:00", IsAvailabel = true},
        new() {Time = "14:00", IsAvailabel = false},
        new() {Time = "15:00", IsAvailabel = true},
    };

    private List<AppointmentModel> _appointments = new()
    {
        new()
        {
            Id = 1,
            DoctorName = "BS Nguyễn Văn Hoàng",
            SpecialtyName = "Nội tổng quát",
            AppointmentTime = new DateTime(2026, 8, 12, 9, 0, 0),
            Status = "Đã xác nhận"
        },
        new()
        {
            Id = 1,
            DoctorName = "BS Trần Thu Hà",
            SpecialtyName = "Tai mũi họng",
            AppointmentTime = new DateTime(2026, 8, 20, 14, 30, 0),
            Status = "Chờ xác nhận"
        }

    };


    // Đặt lịch
    private void BookAppointment()
    {
        var doctor = _doctors.FirstOrDefault(x => x.Id == selectedDoctor);

        var specialty = _specialties.FirstOrDefault(x => x.Id == selectedSpecialty);

        if (doctor == null || specialty == null || selectedDate == null || selectedTime == null)
            return;

        _appointments.Add(new AppointmentModel
        {
            Id = _appointments.Count + 1,
            DoctorName = doctor.Name,
            AppointmentTime = selectedDate.Value.Date.Add(TimeSpan.Parse(selectedTime)),
            Status = "Chờ xác nhận"
        });

        // Xóa dữ liệu đã chọn
        selectedSpecialty = null;
        selectedDoctor = null;
        selectedTime = null;
        reason = "";

    }


    private Color GetColor(string status)
    {
        return status switch
        {
            "Đã xác nhận" => Color.Success,
            "Chờ xác nhận" => Color.Warning,
            "Đã khám" => Color.Secondary,
            _ => Color.Default
        };
    }


    protected override void OnInitialized()
    {
        // Khởi tạo dữ liệu màn hình (chưa hiện thực).
    }
}
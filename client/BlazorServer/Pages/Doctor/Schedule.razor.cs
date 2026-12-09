using BlazorServer.Models;
using BlazorServer.Pages.Appointments;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Doctor;

public partial class Schedule
{
    [Inject] AppointmentApiClient AppointmentApi {get;set;} = default!;
    
    private List<AppointmentModel> Appointments = new();

    private bool _loading = false;
    private bool _processing = false;
    private string? _error;
    private string _message = "";

    protected override async Task OnInitializedAsync()
    {
        await LoadAppointments();
    }

    private async Task LoadAppointments()
    {
        try
        {
            _loading = true;
            _error = null;

            Appointments = await AppointmentApi.GetByDateAsync(DateTime.Today);
        }
        catch (ApiException ex) {_error = ex.Message;}
        catch {_error = "Không kết nối được tới API.";}

        finally {_loading = false;}
    }


    // Lịch hẹn hôm nay
    private List<AppointmentModel> TodayAppointments => 
            Appointments.Where(a => a.AppointmentTime.Date == DateTime.Today).OrderBy(a => a.AppointmentTime).ToList();


    // <!-- Nút tiếp nhận -->
    private async Task AcceptAppointment(int id)
    {
        if (_processing)
            return;

        try
        {
            _processing = true;
            _error = null;

            var success = await AppointmentApi.AcceptAsync(id);
            
        }
        catch (ApiException ex) {_error = ex.Message;}
        
    }

    // <!-- Nút hoàn tất -->
    private async Task CompleteAppointment(int id)
    {
        if (_processing)
            return;

        try
        {
            _processing = true;

            var success = await AppointmentApi.CompleteAsync(id);

        }
        catch(ApiException ex) {_error = ex.Message;}
    }


    // <!-- Nút HỦY -->
    private async Task CancelAppointment(int id)
    {
        if (_processing)
            return;

        try
        {
            _processing = true;

            var success = await AppointmentApi.CancelAsync(id);

        }
        catch (ApiException ex) { _error = ex.Message; }
    }


    // Màu trạng thái
    private Color GetAppointmentStatus(AppointmentStatus status)
    {
        return status switch
        {
            AppointmentStatus.Waiting => Color.Primary,
            AppointmentStatus.Confirmed => Color.Info,
            AppointmentStatus.InProgress => Color.Warning,
            AppointmentStatus.Completed => Color.Success,
            AppointmentStatus.Cancelled => Color.Error,
            _ => Color.Default
        };
    }
    private class ScheduleItem
    {
        public string Time { get; set; } = "";
        public string Mon { get; set; } = "";
        public string Tue { get; set; } = "";
        public string Wed { get; set; } = "";
        public string Thu { get; set; } = "";
        public string Fri { get; set; } = "";
    }

    private List<ScheduleItem> ScheduleItems = new()
    {
        new ScheduleItem
        {
            Time = "08:00",
            Mon = "Ca sáng",
            Tue = "Ca sáng",
            Wed = "",
            Thu = "Ca sáng",
            Fri = "Ca sáng"
        },

        new ScheduleItem
        {
            Time = "10:00",
            Mon = "Ca sáng",
            Tue = "",
            Wed = "Ca sáng",
            Thu = "Ca sáng",
            Fri = ""
        },

        new ScheduleItem
        {
            Time = "13:30",
            Mon = "",
            Tue = "Ca chiều",
            Wed = "Ca chiều",
            Thu = "",
            Fri = "Ca chiều"
        },

        new ScheduleItem
        {
            Time = "15:30",
            Mon = "Ca chiều",
            Tue = "Ca chiều",
            Wed = "",
            Thu = "Ca chiều",
            Fri = ""
        }
    };


    private RenderFragment RenderShift(string shift) => builder =>
{
    builder.OpenComponent<MudChip<string>>(0);
    builder.AddAttribute(1, "Size", Size.Small);
    builder.AddAttribute(2, "Color", GetShiftColor(shift));
    builder.AddAttribute(3, "Variant", Variant.Filled);
    builder.AddAttribute(4, "ChildContent", (RenderFragment)(content =>
    {
        content.AddContent(0, shift);
    }));
    builder.CloseComponent();
};


    private Color GetShiftColor(string shift)
    {
        return shift switch
        {
            "Ca sáng" => Color.Info,
            "Ca chiều" => Color.Secondary,
            _ => Color.Default
        };
    }
}
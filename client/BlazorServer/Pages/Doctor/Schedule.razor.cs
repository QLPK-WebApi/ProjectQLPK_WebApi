using BlazorServer.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorServer.Pages.Doctor;

public partial class Schedule
{
    private List<AppointmentModel> Appointments = new();

    private const string Waiting = "Waiting";
    private const string Confirmed = "Confirmed";
    private const string InProgress = "InProgress";
    private const string Completed = "Completed";
    private const string Cancelled = "Cancelled";


    protected override Task OnInitializedAsync()
    {
        Appointments = new List<AppointmentModel>
        {
            new()
            {
                Id = 1,
                PatientId = 1,
                PatientName = "Nguyễn Thị Lan",
                AppointmentTime = DateTime.Today.AddHours(8).AddMinutes(30),
                Reason = "Đau đầu, chóng mặt",
                Status = Waiting,
            },
            new()
            {
                Id = 2,
                PatientId = 2,
                PatientName = "Trần Văn Bình",
                AppointmentTime = DateTime.Today.AddHours(9),
                Reason = "Tái khám huyết áp",
                Status = Confirmed
            },
            new()
            {
                Id = 3,
                PatientId = 3,
                PatientName = "Lê Minh Châu",
                AppointmentTime = DateTime.Today.AddHours(9).AddMinutes(30),
                Reason = "Ho, sốt nhẹ",
                Status = Confirmed
            },
            new()
            {
                Id = 4,
                PatientId = 4,
                PatientName = "Phạm Quốc Anh",
                AppointmentTime = DateTime.Today.AddHours(8),
                Reason = "Khám tổng quát",
                Status = Completed
            },
        };

        return Task.CompletedTask;
    }

    // <!-- Nút tiếp nhận -->
    private void AcceptAppointment(int id)
    {
        var appointment = Appointments.FirstOrDefault(a => a.Id == id);

        if (appointment == null)
            return;

        if (appointment.Status != Waiting)
            return;

        appointment.Status = InProgress;
        appointment.CheckInTime = DateTime.Now;
    }

    //!-- Nút hoàn tất -->
    private void CompleteAppointment(int id)
    {
        var appointment = Appointments.FirstOrDefault(a => a.Id == id);

        if (appointment == null)
            return;

        if (appointment.Status != InProgress)
            return;

        appointment.Status = Completed;
        appointment.CheckInTime = DateTime.Now;
    }

    private void CancelAppointment(int id)
    {
        var appointment = Appointments.FirstOrDefault(a => a.Id == id);

        if (appointment == null)
            return;

        if (appointment.Status != Waiting)
            return;

        appointment.Status = Cancelled;
        StateHasChanged();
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

    // private RenderFragment RenderShift(string shift)
    // {


    //         < MudChip T = "string"
    //                 Size = "Size.Small"
    //                 Color = "@GetShiftColor(shift)"
    //                 Variant = "Variant.Filled" >

    //                 @shift

    //         </ MudChip >
    // }


    private Color GetShiftColor(string shift)
    {
        return shift switch
        {
            "Ca sáng" => Color.Info,
            "Ca chiều" => Color.Error,
            _ => Color.Default
        };
    }
}
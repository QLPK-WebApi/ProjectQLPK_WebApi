using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models;
public class AppointmentModel
{
    public int Id { get; set; }
    public string PatientName { get; set; } = "";
    public string DoctorName { get; set; } = "";
    public DateTime AppointmentTime { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime? CheckInTime { get; set; }
    public DateTime? CompleteAt { get; set; }
    public string? CancelReason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public enum AppointmentStatus
{
    Waiting,
    Confirmed,
    InProgress,
    Completed,
    Cancelled
}



public class CreateAppointmentModel
{
    [Required(ErrorMessage = "Tên bệnh nhân không được để trống")]
    public string PatientName { get; set; } = string.Empty;


    [Required(ErrorMessage = "Tên bác sĩ không được để trống.")]
    public string DoctorName { get; set; } = string.Empty;

    [Required]
    public DateTime AppointmentTime { get; set; } = DateTime.Now;

    [MaxLength(255)]
    public string? Reason { get; set; }

    [MaxLength(255)]
    public string? Notes { get; set; }
}


public class AvailableSlotModel // Khung giờ trống
{
    public string Time {get;set;} = string.Empty;
    public bool IsAvailabel {get;set;}
    
}


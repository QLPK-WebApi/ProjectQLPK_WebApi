

using System.ComponentModel.DataAnnotations;

namespace App_QLPK.Application.DTO.Appointments;

public class CreateAppointmentDTO
{
    [Required]
    public int PatientId { get; set; }


    public string PatientName {get;set;} = null!;

    [Required]
    public int DoctorId { get; set; }

    public string DoctorName {get;set;} = null!;


    [Required]
    public DateTime AppointmentTime { get; set; }

    [MaxLength(255)]
    public string? Reason { get; set; }

    [MaxLength(255)]
    public string? Notes { get; set; }
}
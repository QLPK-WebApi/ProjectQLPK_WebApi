using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.DTO;

public class PermissionDTO
{
    public bool Appointments { get; set; }
    public bool Records { get; set; }
    public bool Prescriptions { get; set; }
    public bool Orders { get; set; }
    public bool Catalog { get; set; }
    public bool Invoices { get; set; }
    public bool Reports { get; set; }

}
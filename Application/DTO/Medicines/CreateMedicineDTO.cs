using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace App_QLPK.Application.DTO;


public class CreateMedicineDTO
{
    [Required]
    public string MedicineName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int Quantity { get; set; }
    public int Stock { get; set; }
    public decimal Price { get; set; }

    public string Unit {get;set;} = string.Empty;
}
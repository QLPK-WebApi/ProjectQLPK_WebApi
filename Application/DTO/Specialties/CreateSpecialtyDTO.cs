using System.ComponentModel.DataAnnotations;

namespace App_QLPK.Application.DTO;

public class CreateSpeciatyDTO
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    
}
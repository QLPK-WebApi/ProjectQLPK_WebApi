using System.ComponentModel.DataAnnotations;

namespace App_QLPK.Application.DTO;

public class ServiceDTO
{
    public int Id { get; set; }

    public string? ServiceName { get; set; } = string.Empty;
    public string ServiceCode { get; set; } = string.Empty;

    public string? Description { get; set; }
    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class CreateServiceDTO
{

    [Required]
    public string ServiceName { get; set; } = "";

    public string? Description { get; set; }

    public decimal Price { get; set; }
}
namespace App_QLPK.Application.DTO.ServiceResultDTO;


public class ServiceResultDTO
{
    public int Id { get; set; }
    public int ServiceOrderId { get; set; }
    public int TestByDoctorId { get; set; }

    public string ResultText { get; set; } = string.Empty;
    public string Conclusion { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}




public class SaveServiceResultDTO
{
    public int ResultDetailId { get; set; }

    public List<ServiceResultDTO> Results { get; set; } = new();
}
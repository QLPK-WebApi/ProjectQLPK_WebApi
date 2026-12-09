namespace App_QLPK.Application.DTO;

public class SpecialtyDTO
{
    public int Id {get;set;}
    public string Name {get;set;} = string.Empty;
    public string? Description {get;set;} 
    public DateTime CreatedAt {get;set;}
}
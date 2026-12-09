using System.Text.Json.Serialization;

namespace App_QLPK.Application.DTO;

public class CreateUserDTO
{
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string Password {get;set;} = string.Empty;
    public string? Alias { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? AdditionalData {get;set;}
 

    public string RoleCode { get; set; } = string.Empty;
}
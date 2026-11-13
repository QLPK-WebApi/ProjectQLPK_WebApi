namespace App_QLPK.Application.DTO;

public class UserDetailDTO
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string RoleName { get; set; } = null!;

    public PermissionDTO Permissions { get; set; } = new();


}
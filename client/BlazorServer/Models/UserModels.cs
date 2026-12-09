using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models;


public class UserModel
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

}


public class CreateUserModel
{
    [Required(ErrorMessage = "Username cannot be blank !")]
    [RegularExpression(@"^[a-zA-Z0-9_]{6,32}$", ErrorMessage = "Username must be 6-32 characters long contain only letters, numbers, and underscores (_).")]
    public string Username { get; set; } = string.Empty;


    [Required(ErrorMessage = "Cannot be blank !")]
    public string FullName { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email cannot be blank !")]
    [EmailAddress(ErrorMessage = "Email is invalid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number cannot be blank !")]
    [RegularExpression(@"^0(3|5|7|8|9)[0-9]{8}$", ErrorMessage = "Phone number is invalid.")]
    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string RoleCode { get; set; } = string.Empty;
}




public class PermissionModel
{
    public bool Appointments { get; set; }

    public bool Records { get; set; }

    public bool Prescriptions { get; set; }

    public bool Orders { get; set; }

    public bool Catalog { get; set; }

    public bool Invoices { get; set; }

    public bool Reports { get; set; }
}

public class UserDetailModel
{
    public int Id {get;set;}
    public string Username {get; set;} = null!;
    public string FullName {get;set;} = null!;
    public string RoleName {get; set;} = null!;
    public PermissionModel Permissions {get;set;} = new();
}
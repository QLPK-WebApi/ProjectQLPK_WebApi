namespace App_QLPK.Application.DTO.Auth;

public static class RolePermissions
{
    public static PermissionDTO GetPermissions(string roleCode)
    {
        return roleCode switch
        {
            "Admin" => new PermissionDTO
            {
                Appointments = true,
                Records = true,
                Prescriptions = true,
                Orders = true,
                Catalog = true,
                Invoices = true,
                Reports = true,
            },

            "Doctor" => new PermissionDTO
            {
                Appointments = true,
                Records = true,
                Prescriptions = true,
                Orders = true,
                Catalog = true,
                Invoices = false,
                Reports = true,
            },

            "Receptionist" => new PermissionDTO
            {
                Appointments = true,
                Records = true,
                Prescriptions = false,
                Orders = false,
                Catalog = true,
                Invoices = true,
                Reports = false,
            },

            "Patient" => new PermissionDTO
            {
                Appointments = true,
                Records = true,
                Prescriptions = true,
                Orders = true,
                Catalog = false,
                Invoices = true,
                Reports = false,
            },

            _ => new PermissionDTO()
        };
    }
}
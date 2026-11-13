using System.Linq.Expressions;
using BlazorServer.Models;
using BlazorServer.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorServer.Pages.Admin;

public partial class Users
{
    [Inject] private UserApiClient Api {get;set;} = default!;

    PagedResult<UserModel>? _result;
    private string? _error;
    private bool _loading;
    private string? _keyword;
    private bool _showCreate;
    protected override Task OnInitializedAsync()
        => LoadAsync(1);

    private async Task LoadAsync(int pageIndex)
    {
        _loading = true;
        _error = null;

        try
        {
            _result = await Api.GetPagedAsync(pageIndex, 10, _keyword);
        }
        catch (ApiException ex) { _error = ex.Message; }
        catch { _error = "Không kết nối được tới Api."; }
        finally { _loading = false; }
    }

    private void OpenCreate() => _showCreate = true;

    private async Task OnCreated()
    {
        _showCreate = false;
        await LoadAsync(1);
    }




    private async Task OnSearchKey(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            await SearchUserAsync();
        
    }
    private async Task SearchUserAsync()
    {
        _permission = new PermissionModel();
        _selectedUser = null;
        _error = null;

        await LoadAsync(1);

        /*
            StringComparison : so sánh chuỗi,
            Ordinal : theo ký tự, 
            IgnoreCase : không phân biệt hoa/ thường
        */

    }



    private async Task ChangeRole(UserModel user, string roleName)
    {
        if (user.RoleName == roleName)
            return;

        try
        {
            await Api.ChangeRoleAsync(user.Id, roleName);
            user.RoleName = roleName;
        }
        catch (ApiException ex)
        {
            _error = ex.Message;
        }
    }


    private PermissionModel _permission = new();

    private UserModel? _selectedUser;
    private async Task SelectedUser(UserModel user)
    {
        _error = null;
        _loading = true;

        try
        {

            var result = await Api.GetUserDetailAsync(user.Id);
            if (result is null)
            {
                _error = "Không tìm thấy user.";
                return;
            }

            if (result.Permissions is null)
            {
                _error = "Không tìm thấy thông tin phân quyền.";
                return;
            }
                
            _permission = new PermissionModel
            {
                Appointments = result.Permissions.Appointments,
                Records = result.Permissions.Records,
                Prescriptions = result.Permissions.Prescriptions,
                Orders = result.Permissions.Orders,
                Catalog = result.Permissions.Catalog,
                Invoices = result.Permissions.Invoices,
                Reports = result.Permissions.Reports
            };

            _selectedUser = user;

        }
        catch (ApiException ex) { _error = ex.Message; }

        finally { _loading = false;}
    }
    
}
using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;

namespace App_QLPK.Application.Interfaces.Services;


public interface IUserService
{
    Task<UserDTO> CreateAsync(CreateUserDTO dto, CancellationToken ct = default);

    Task<PagedResult<UserDTO>> GetPagedAsync(int pageIndex, int pageSize, string? keyword, CancellationToken ct = default);

    Task<UserDetailDTO> GetDetailByIdAsync(int userId, CancellationToken ct = default);

    Task<UserDTO> UpdateRoleAsync(int id, UpdateUserRoleDTO dto, CancellationToken ct = default);
}
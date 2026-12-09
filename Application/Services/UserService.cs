
using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.DTO.Auth;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IPasswordHasher _hasher;
    public UserService(IUserRepository userRepo, IRoleRepository roleRepo, IPasswordHasher hasher)
    {
        _roleRepo = roleRepo;
        _userRepo = userRepo;
        _hasher = hasher;
    }



    public async Task<UserDTO> CreateAsync(CreateUserDTO dto, CancellationToken ct = default)
    {
        var existed = await _userRepo.GetByUsernameAsync(dto.Username, ct);

        if (existed != null)
            throw new AppException("Username đã tồn tại.");

        var roleExisted = await _roleRepo.GetByCodeAsync(dto.RoleCode, ct);

        if (roleExisted == null)
            throw new AppException($"Role '{dto.RoleCode}' không tồn tại.");


        var user = new User
        {
            Username = dto.Username,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            PasswordHash = _hasher.Hash(dto.Password),
            Address = dto.Address,
            Alias = dto.Alias,
            RoleId = roleExisted.Id,
            IsActive = true,
            AdditionalData = dto.AdditionalData,
            CreatedAt = DateTime.UtcNow
        };

        
        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangedAsync(ct);

        return new UserDTO
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Phone = user.Phone,
            RoleName = roleExisted.Name,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }


    public async Task<PagedResult<UserDTO>> GetPagedAsync(int pageIndex, int pageSize, string? keyword, CancellationToken ct = default)
    {
        if (pageIndex < 1) pageIndex = 1;

        if (pageSize is < 1 or > 100) pageSize = 10;

        var (items, total) = await _userRepo.GetPagedAsync(pageIndex, pageSize, keyword, ct);
    
        return new PagedResult<UserDTO>
        {
            Items = items.Select(u => new UserDTO
            {   
                Id = u.Id,
                Username = u.Username,
                FullName = u.FullName,
                Phone = u.Phone!,
                RoleName = u.Role.Name,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToList(),
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = total,
        };
    }



    public async Task<UserDetailDTO> GetDetailByIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await _userRepo.GetDetailByIdAsync(userId, ct);

        if (user is null)
            throw new AppException("User không tồn tại.");

        var permissions = RolePermissions.GetPermissions(user.Role.Code);

        return new UserDetailDTO
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            RoleName = user.Role.Name,
            Permissions = permissions,
        };
    }

    public async Task<UserDTO> UpdateRoleAsync(int userId, UpdateUserRoleDTO dto, CancellationToken ct = default)
    {
        var user = await _userRepo.GetByIdAsync(userId, ct);
        if (user is null)
            throw new AppException ("User không tồn tại.");

        var updatedUser = await _userRepo.UpdateUserRole(user, dto.RoleName, ct);
        if (updatedUser is null)
            throw new AppException ("RoleName không tồn tại.");
        

        return new UserDTO
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            RoleName = user.Role.Name,
            IsActive = user.IsActive,
            UpdatedAt = DateTime.UtcNow,
        };



    }
}






using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.Auth;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Services;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher _hasher;
    private readonly IUserRepository _userRepo;
    private readonly IPatientRepository _patientRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IJwtTokenService _jwt;

    public AuthService(IUserRepository userRepo,IPatientRepository patientRepo, IRoleRepository roleRepo, IPasswordHasher hasher, IJwtTokenService jwt)
    {
        _userRepo = userRepo;
        _patientRepo = patientRepo;
        _roleRepo = roleRepo;
        _hasher = hasher;
        _jwt = jwt;
    }



public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username, ct);

        if(user == null || user.IsDeleted || !user.IsActive)
        {
            throw new AppException("Tài khoản không tồn tại hoặc đã bị khóa.");
        }

        if(!_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AppException("Sai tên đăng nhập hoặc mật khẩu.");
        }


        var (token, expiresAt) = _jwt.GenerateToken(user);
        
        user.LastLoginAt = DateTime.UtcNow;
        await _userRepo.UpdateAsync(user, ct); // lưu vào DB
        
        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role?.Code ?? "", /* - nếu user.Role?.Code không null thì lấy giá trị Code
                                                - nếu user.Role.Code = null thì lấy giá trị "" (rỗng) */
            } 
        };
    }

    public async Task<LoginResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var existingUser = await _userRepo.GetByUsernameAsync(request.Username, ct);

        if (existingUser != null)
            throw new AppException("Username đã tồn tại.");

        var role = await _roleRepo.GetByCodeAsync("Patient", ct);
        if (role == null)
            throw new AppException("Role không tồn tại.");

        var user = new User
        {
            Username = request.Username,
            FullName = request.FullName,
            PasswordHash = _hasher.Hash(request.Password),
            RoleId = role.Id,
            Alias = request.Alias,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };


        var patient  = new Patient
        {
            User = user,
            DateOfBirth = request.DateOfBirth,
            CreatedAt = DateTime.UtcNow
        };


        await _userRepo.AddAsync(user, ct);
        await _patientRepo.AddAsync(patient, ct);

        await _userRepo.SaveChangedAsync(ct);
        

        var (token, expiresAt) = _jwt.GenerateToken(user);

        user.LastLoginAt = DateTime.UtcNow;
        await _userRepo.UpdateAsync(user, ct);


        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Role = role.Code ?? ""
            }
        };
    }
}
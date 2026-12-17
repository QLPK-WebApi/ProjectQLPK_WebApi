using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Application.Mapping;
using App_QLPK.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Services;


public class DoctorService : IDoctorService
{
    private readonly IUserRepository _userRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IDoctorRepository _doctorRepo;
    private readonly ISpecialtyRepository _specialtyRepo;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _unitOfWork;


    public DoctorService(
        IUserRepository userRepo,
        ISpecialtyRepository specialtyRepo,
        IDoctorRepository doctorRepo,
        IRoleRepository roleRepo,
        IPasswordHasher hasher,
        IUnitOfWork unitOfWork)
    {
        _userRepo = userRepo;
        _specialtyRepo = specialtyRepo;
        _doctorRepo = doctorRepo;
        _roleRepo = roleRepo;
        _hasher = hasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<DoctorDTO> CreateAsync(CreateDoctorDTO dto, CancellationToken ct = default)
    {
        
           // check username
            var existed = await _doctorRepo.GetByUsernameAsync(dto.FullName, ct);

            if (existed != null)
                throw new AppException("Username đã tồn tại.");

            // lấy role Doctor
            var role = await _roleRepo.GetByCodeAsync("Doctor", ct);

            if (role == null)
                throw new AppException("Role Doctor không tồn tại.");
            
            // hash Password
            var hash = _hasher.Hash(dto.Password);

            // Tạo user
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = hash,
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                RoleId = role.Id,
                IsActive = true,
                CreatedAt = dto.CreatedAt,
            };
            await _userRepo.AddAsync(user, ct); // Add User



            // Add Specialty
            var specialties = new List<Specialty>();

            foreach (var spec in dto.SpecialtyNames)
            {
                var name = spec.Trim();

                var existedSpec = await _specialtyRepo.GetByNameAsync(name, ct);
                if (existedSpec != null)
                {
                    specialties.Add(existedSpec); 
                    
                }
                else
                {
                    var newSpec = new Specialty
                    {
                        Name = name,
                        Description = dto.SpecialtyDescription,
                        CreatedAt = DateTime.UtcNow,
                    };

                    await _specialtyRepo.AddAsync(newSpec, ct); // Add vào database

                    specialties.Add(newSpec); // Add vào List<Specialty>()
                }
            }

            // Tạo Doctor
            var doctor = new Doctor
            {
                UserId = user.Id,
                LicenseNumber = dto.LicenseNumber,
                Biography = dto.Biography,
                IsActive = true,
                CreatedAt = dto.CreatedAt,
                DoctorSpecialties = specialties.Select(s => new DoctorSpecialty
                {
                    Specialty = s
                }).ToList()
            };


            await _doctorRepo.AddAsync(doctor, ct);
            await _unitOfWork.SaveChangesAsync(ct);


            return doctor.ToDto();
            
        
    }

    public async Task<List<DoctorDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepo.GetAllWithDetails()
                        .Select(d => new DoctorDTO
                        {
                            Id = d.Id,
                            Name = d.User.FullName ?? string.Empty,
                            Phone = d.User.Phone,

                            Specialties = d.DoctorSpecialties
                            .Where(ds => ds.Specialty != null)
                            .Select(ds => ds.Specialty.Name)
                            .ToList()
                        }).ToListAsync(ct);

                

        return doctors;
    }

    public async Task<List<DoctorDTO>> GetBySpecialtyAsync(int SpecialtyId, CancellationToken ct = default)
    {
        if (SpecialtyId <= 0)
            throw new AppException("Chuyên khoa không hợp lệ.");
        
        var doctors = await _doctorRepo.GetBySpecialtyAsync(SpecialtyId, ct);

        return doctors.Select(d => new DoctorDTO
        {
            Id = d.Id,
            Name = d.User.FullName,
            Phone = d.User.Phone,
            Specialties = d.DoctorSpecialties.Select(ds => ds.Specialty.Name)
            .ToList()
        }).ToList();
    }
}
using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Services;


public class SpecialtyService : ISpecialtyService
{

    private readonly ISpecialtyRepository _specialtyRepo;

    public SpecialtyService(ISpecialtyRepository specialtyRepo)
        => _specialtyRepo = specialtyRepo;


    public async Task<List<SpecialtyDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var specialties = await _specialtyRepo.GetAll()
                            .Select(sp => new SpecialtyDTO
                            {
                                Id = sp.Id,
                                Name = sp.Name,
                                Description = sp.Description
                            }).ToListAsync();
        return specialties;
                            

    }

    public async Task<SpecialtyDTO> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var specialty = await _specialtyRepo.GetByIdAsync(id, ct);

        if (specialty is null)
            throw new AppException("Chuyên khoa không tồn tại");

        var result = new SpecialtyDTO
        {
            Id = specialty.Id,
            Name = specialty.Name,
            Description = specialty.Description
        };

        return result;
    }



    public async Task<SpecialtyDTO> CreateAsync(CreateSpeciatyDTO dto, CancellationToken ct = default)
    {
        if(await _specialtyRepo.ExistsAsync(dto.Name, ct))
            throw new AppException("Chuyên khoa đã tồn tại.");
        
        var entity = new Specialty
        {
            
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        await _specialtyRepo.AddAsync(entity);
        await _specialtyRepo.SaveChangesAsync(ct);

        return new SpecialtyDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt
        };
    }
}
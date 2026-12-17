using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Services;


public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _medicineRepo;

    public MedicineService(IMedicineRepository medicineRepo)
        =>_medicineRepo = medicineRepo;

    public async Task<List<MedicineDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var medicines = await _medicineRepo.GetAll()
                            .Select(m => new MedicineDTO
                            {
                                Id = m.Id,
                                MedicineName = m.Name,
                                MedicineCode = m.Code,
                                Price = m.Price,
                                Description = m.Description,
                                Stock = m.Stock,
                            }).ToListAsync(ct);
        return medicines;
    }

    public async Task<MedicineDTO> CreateAsync(CreateMedicineDTO dto, CancellationToken ct = default)
    {
        if (await _medicineRepo.ExistsAsync(dto.MedicineName, ct))
            throw new AppException ("Thuốc đã tồn tại.");
        
        var entity = new Medicine
        {
            Name = dto.MedicineName,
            Code = "",
            Description = dto.Description,
            Quantity = dto.Quantity,
            Price = dto.Price,
            Stock = dto.Stock,
            MinStock = 100,
            IsActive = true,
            CreatedAt = DateTime.UtcNow

        };

        await _medicineRepo.AddAsync(entity);
        await _medicineRepo.SaveChangesAsync(ct);

        entity.Code = $"Med-{entity.Id:D4}";
        await _medicineRepo.SaveChangesAsync(ct);


        return new MedicineDTO
        {
            Id = entity.Id,
            MedicineName = entity.Name,
            MedicineCode = entity.Code,
            Quantity = entity.Quantity,
            Price = entity.Price,
            Stock = entity.Stock,
            CreatedAt = entity.CreatedAt
        };

    }

    public async Task<List<MedicineDTO>> SearchMedicineAsync(string keyword, CancellationToken ct = default)
    {
        var medicines = await _medicineRepo.SearchAsync(keyword, ct);

        return medicines.Select(m => new MedicineDTO
        {
            Id = m.Id,
            MedicineName = m.Name,
            Quantity = m.Quantity,
            Price = m.Price
        }).ToList();
    }
}
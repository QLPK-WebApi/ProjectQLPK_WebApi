using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces;
using App_QLPK.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Services;

public class Service : IService
{
    private readonly IServiceRepository _serviceRepo;

    public Service(IServiceRepository serviceRepo)
        => _serviceRepo = serviceRepo;

    public async Task<List<ServiceDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var services = await _serviceRepo.GetAll()
                            .Select(s => new ServiceDTO
                            {
                                Id = s.Id,
                                ServiceName = s.Name,
                                ServiceCode = s.Code,
                                Description = s.Description,
                                Price = s.Price
                            }).ToListAsync(ct);
        return services;
    }

    public async Task<ServiceDTO> CreateAsync(CreateServiceDTO dto, CancellationToken ct = default)
    {
        if (await _serviceRepo.ExistsAsync(dto.ServiceName, ct))
            throw new AppException("Chuyên khoa đã tồn tại.");

        var entity = new Domain.Entities.Service
        {
            Name = dto.ServiceName,
            Code = "",
            Price = dto.Price,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        await _serviceRepo.AddAsync(entity);
        await _serviceRepo.SaveChangesAsync(ct);

        entity.Code = $"SERV-{entity.Id:D3}";
        await _serviceRepo.SaveChangesAsync(ct);



        return new ServiceDTO
        {
            Id = entity.Id,
            ServiceName = entity.Name,
            ServiceCode = entity.Code,
            Description = entity.Description,
            Price = entity.Price,
            CreatedAt = entity.CreatedAt
        };
    }
}
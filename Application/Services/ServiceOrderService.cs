using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.ServiceOrdes;
using App_QLPK.Application.Interfaces;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using App_QLPK.Domain.Enums;

namespace App_QLPK.Application.Services;


public class ServiceOrderService : IServiceOrderService
{
    readonly private IServiceOrderRepository _svoRepo;

    public ServiceOrderService(IServiceOrderRepository svoRepo)
        => _svoRepo = svoRepo;

    public async Task<List<ServiceOrderDTO>> CreateAsync(CreateServiceOrderDTO dto, CancellationToken ct = default)
    {
        var orders = new List<ServiceOrder>();

        foreach (var serviceId in dto.ServiceIds)
        {
            var order = new ServiceOrder
            {
                MedicalRecordId = dto.MedicalRecordId,
                ServiceId = serviceId,
                Status = ServiceStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _svoRepo.AddAsync(order, ct);

            orders.Add(order);
        }

        await _svoRepo.SaveChangesAsync(ct);

        
        var result  = orders.Select(svo => new ServiceOrderDTO
        {
            Id = svo.Id,
            MedicalRecordId = svo.MedicalRecordId,
            ServiceId = svo.ServiceId,
            Status = svo.Status.ToString(),
            UnitPrice = svo.UnitPrice,
            Notes = svo.Notes,
            CreatedAt = svo.CreatedAt
        }).ToList();

        return result;

    }

    public async Task<ServiceOrderDTO> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var svo = await _svoRepo.GetByIdAsync(id, ct);

        if (svo is null)
            throw new AppException("Dịch vụ chỉ định không tồn tại.");
        
        var result = new ServiceOrderDTO
        {
            Id = svo.Id,
            MedicalRecordId = svo.MedicalRecordId,
            ServiceId  = svo.ServiceId,
            Status = svo.Status.ToString(),
            UnitPrice = svo.UnitPrice,
            Notes = svo.Notes,
            CreatedAt = svo.CreatedAt
        };

        return result;



    
    }
}
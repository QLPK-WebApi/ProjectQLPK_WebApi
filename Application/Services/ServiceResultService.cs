using App_QLPK.Application.Common;
using App_QLPK.Application.DTO.ServiceResultDTO;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Services;


public class ServiceResultService : IServiceResult
{
    private readonly IServiceResultRepository _srRepo;

    public ServiceResultService(IServiceResultRepository srRepo)
        => _srRepo = srRepo;


    public async Task<List<ServiceResultDTO>> SaveAsync(SaveServiceResultDTO dto, CancellationToken ct = default)
    {
        var entities = dto.Results.Select(x => new ServiceResult
        {
            Id = dto.ResultDetailId,
            ServiceOrderId = x.ServiceOrderId,
            TestByDoctorId = x.TestByDoctorId,
            ResultText = x.ResultText,
            Conclusion = x.Conclusion,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        var results = new List<ServiceResultDTO>();

        foreach (var entity in entities)
        {
            var res = await _srRepo.SaveAsync(entity, ct);

            if (res is null)
                throw new AppException("Không thể lưu kết quả");
            
            results.Add(new ServiceResultDTO
            {
                ServiceOrderId = res.ServiceOrderId,
                TestByDoctorId = res.TestByDoctorId,
                ResultText = res.ResultText,
                Conclusion = res.Conclusion,
                CreatedAt = res.CreatedAt
            });
        }

        return results;

    }
}
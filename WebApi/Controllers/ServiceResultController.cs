using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO.ServiceResultDTO;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/service-results/save")]
    [ApiController]
    [Authorize]
    public class ServiceResultController : ControllerBase
    {
        private readonly IServiceResult _service;
        public ServiceResultController(IServiceResult service)
            => _service = service;


        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Save(SaveServiceResultDTO dto, CancellationToken ct)
        {
            var result = await _service.SaveAsync(dto, ct);

            return Ok(new {message = "Kết quả được lưu thành công!", data = result});
        }

        
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO.ServiceOrdes;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/service-orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IServiceOrderService _service;
        
        public OrdersController(IServiceOrderService service)
            => _service = service;

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);

            return Ok(new {message = "Dịch vụ chỉ định được lấy thành công!", data = result});
        }

        
        
        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreateServiceOrderDTO dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);

            return Ok(new {message = "Phiếu chỉ định được tạo thành công!", data = created});
        }
        

        
        

    }
}
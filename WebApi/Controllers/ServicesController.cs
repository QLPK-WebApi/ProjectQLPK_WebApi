using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IService _service;
        public ServicesController(IService service)
            => _service = service;
        

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);

            return Ok(new {message = "Lấy danh sách thành công", data = result});
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceDTO dto, CancellationToken ct)
        {
            var result = await _service.CreateAsync(dto, ct);

            return Ok(new {message = "Dịch vụ mới được tạo thành công.", data = result});
        }

        
    }
}
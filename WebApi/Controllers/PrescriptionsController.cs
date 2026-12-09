using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO.Precriptions;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _service;
        public PrescriptionsController(IPrescriptionService service)
            => _service = service;


        [HttpGet("{id:int}")]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> GetById([FromQuery] int id, CancellationToken ct)
        {
            var result = await _service.GetPrescriptionById(id, ct);

            return Ok(new {message = "Lấy thông tin đơn thuốc thành công!", data = result});
        }



        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Create([FromBody] CreatePrescriptionDTO dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new {id = created.Id}, 
                                    new {message = "Tạo và lưu đơn thuốc thành công", data = created });
        }
        

        
        
    }
}
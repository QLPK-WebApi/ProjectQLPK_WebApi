using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _service;
        public MedicinesController(IMedicineService service)
            => _service = service;
        

        [HttpGet("")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);

            return Ok(new {message = "Lấy danh sách thành công", data = result});
        }

        

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateMedicineDTO dto, CancellationToken ct)
        {
            var result = await _service.CreateAsync(dto, ct);

            return Ok(new {message = "Thuốc được tạo mới thành công.", data = result});
        }


        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync([FromQuery] string keyword, CancellationToken ct)
        {
            var res = await _service.SearchMedicineAsync(keyword, ct);

            return Ok(new {message = "Search thành công!", data = res});
        }
    }
}
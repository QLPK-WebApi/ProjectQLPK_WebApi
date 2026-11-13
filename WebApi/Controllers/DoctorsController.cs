using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DoctorsController : ControllerBase
{

    private readonly IDoctorService _service;
    public DoctorsController(IDoctorService service)
        => _service = service;


    [HttpPost("Create")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync([FromBody] CreateDoctorDTO dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return Ok(new { message = "Tạo thành công.", data = created });
    }


}

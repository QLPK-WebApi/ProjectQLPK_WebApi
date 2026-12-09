
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace App_QLPK.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DoctorsController : ControllerBase
{

    private readonly IDoctorService _service;
    public DoctorsController(IDoctorService service)
        => _service = service;


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateAsync([FromBody] CreateDoctorDTO dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return Ok(new { message = "Tạo thành công.", data = created });
    }




    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAsync(CancellationToken ct)
    {
        var doctors = await _service.GetAllAsync(ct);

        return Ok(new {message = "Lấy danh sách thành công", data = doctors});
    }



    


}

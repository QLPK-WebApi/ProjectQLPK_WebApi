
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
    public async Task<IActionResult> GetAsync(CancellationToken ct)
    {
        var doctors = await _service.GetAllAsync(ct);

        return Ok(new {message = "Lấy danh sách thành công", data = doctors});
    }


    [HttpGet("by-specialty/{specialtyId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySpecialty([FromRoute] int SpecialtyId, CancellationToken ct)
    {
        Console.WriteLine($"URL thực tế: {Request.Path}");
        Console.WriteLine($"Route value: {RouteData.Values["specialtyId"]}");
        
        Console.WriteLine($"SpecialtyId nhận từ URL: {SpecialtyId}");

        var res = await _service.GetBySpecialtyAsync(SpecialtyId, ct);

        return Ok (new {message = "Lấy danh sách theo bác sĩ chuyên khoa thành công", data = res});
    }




    


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.DTO.Appointments;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace App_QLPK.WebApi.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize] // mọi Endpoint yêu cầu Jwt hợp lệ
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _service;
    public AppointmentsController(IAppointmentService servece)
        => _service = servece;


    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? keyword = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedAsync(pageIndex, pageSize, keyword, ct);
        
        return Ok(new { message = "Thành công", data = result });
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);

        return Ok(new { message = "Thành công", data = dto });
    }



    [HttpPost]
    [Authorize(Roles = "Admin, Receptionist, Doctor")]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentDTO dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            new { message = "Tạo lịch hẹn thành công", data = created });
    }


    [HttpPut("Update/{id:int}")]
    [Authorize(Roles = "Admin, Receptionist, Doctor")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDTO dto, CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, dto, ct);
        return Ok(new { message = "Cập nhật thành công", data = updated });
    }



    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Doctor, Recetionist")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] UpdateAppointmentStatusDTO dto, CancellationToken ct)
    {
        var updated = await _service.ChangeStatusAsync(id, dto, ct);
        return Ok(new {message = "Đổi trạng thái thành công", data = updated});
    }


    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin, Receptionist")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return Ok(new { message = "Đã hủy lịch hẹn." });
    }


    [HttpGet("by-date")]
    [Authorize(Roles = "Admin, Doctor, Receptionist")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime? date, CancellationToken ct)
    {
        var result = await _service.GetByDateAsync(date.Value, ct);

        return Ok(new {message = "Lấy lịch hẹn thành công.", data = result});
    }

    [HttpPut("{id:int}/accept")]
    [Authorize(Roles = "Doctor, Receptionist")]
    public async Task<IActionResult> Accept(int id,[FromBody] UpdateAppointmentStatusDTO dto, CancellationToken ct)
    {
        var result = await _service.ChangeStatusAsync(id, dto, ct);

        return Ok(new {message = "Tiếp nhận lịch hẹn thành công."});
    }

    [HttpPut("{id:int}/complete")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Complete(int id, [FromBody] UpdateAppointmentStatusDTO dto, CancellationToken ct)
    {
        var result = await _service.ChangeStatusAsync(id, dto, ct);
        return Ok(new {message = "Lịch hẹn hoàn tất"});
    }
}

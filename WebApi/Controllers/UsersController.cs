using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_QLPK.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        public UsersController(IUserService service)
            => _service = service;


        [HttpGet]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null,
            CancellationToken ct = default)
        {
            var result = await _service.GetPagedAsync(pageIndex, pageSize, keyword, ct);
            return Ok(new { message = "Thành công", data = result});
        }
        


        [HttpGet("{userId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int userId, CancellationToken ct)
        {
            var user = await _service.GetDetailByIdAsync(userId, ct);
            return Ok(new {message = "Lấy thông tin user thành công", data = user});
        }


        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAsync([FromBody] CreateUserDTO dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);
            return Ok(new {message = "Tạo User thành công.", data = created});
        }


        [HttpPut("{userId:int}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int userId, [FromBody] UpdateUserRoleDTO dto, CancellationToken ct)
        {
            var user = await _service.UpdateRoleAsync(userId, dto, ct);
            return Ok(new {message = "update Role thành công.", data = user});
            
        }

        
    }
}
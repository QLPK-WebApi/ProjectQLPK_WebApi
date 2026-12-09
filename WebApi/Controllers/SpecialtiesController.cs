using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;





namespace App_QLPK.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ISpecialtyService _service;
        public SpecialtiesController(ISpecialtyService service)
            => _service = service;
        

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);

            return Ok(new {message = "Lấy danh sách thành công", data = result});
        }



        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var specialty = await _service.GetByIdAsync(id, ct);

            return Ok(new {message = "Lấy thông tin chuyên khoa thành công", data = specialty});
        }

        
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateSpeciatyDTO dto, CancellationToken ct)
        {
            var created = await _service.CreateAsync(dto, ct);
            return Ok(new {message = "Chuyên khoa được tạo mới thành công.", data = created});
        }
    }
}
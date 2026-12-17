using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/medical-record")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        readonly private IMedicalRecordService _service;
        public MedicalRecordsController(IMedicalRecordService service)
            => _service = service;

        [HttpGet("visits")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);

            return Ok (new {message = "Lấy danh sách lượt khám thành công!", data = result});
        }
        

        
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App_QLPK.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using WebApi.Models;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;
        public PatientsController(IPatientService service)
            => _service = service;
        
        [HttpGet("{patientid:int}")]
        public async Task<IActionResult> GetById(int patientId, CancellationToken ct)
        {
            var patient = await _service.GetByIdAsync(patientId, ct);

            return Ok(new {message = "Lấy thông tin bệnh nhân thành công.", data = patient});
        }


        [HttpGet("profile")]
        public async Task<IActionResult> Getprofile(int patientId, CancellationToken ct)
        {
            var res = await _service.GetProfileAsync(patientId, ct);

            return Ok(new {message = "Hồ sơ bệnh nhân được lấy thành công!", data = res});
        }
        


    }
}
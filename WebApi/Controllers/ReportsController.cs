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
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _service;
        
        public ReportsController(IReportService service)
            =>_service = service;

        [HttpGet("Overview")]
        public async Task<IActionResult> GetOverview(
            [FromQuery] string period,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            CancellationToken ct)
        {
            var result = await _service.GetOverviewAsync(period, fromDate, toDate, ct);
            
            return Ok(new {message = "Lấy dữ liệu thành công.", data = result});
        }
        
                
    }
}
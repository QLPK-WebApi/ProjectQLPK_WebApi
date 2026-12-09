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
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _service;
        public InvoicesController(IInvoiceService service)
            => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);

            return Ok(new {message = "Lấy danh sách hóa đơn thành công", data = result});

        }

        [HttpPut("{id:int}/confirm-payment")]
        public async Task<IActionResult> ConfirmPayment(int id, CancellationToken ct)
        {
             await _service.ConfirmPaymentAsync(id, ct);

            return Ok(new {message = "Thanh toán thành công."});
        }
        

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken ct)
        {
            var result = await _service.GetInvoiceDetailAsync(id, ct);

            return Ok(new {message = "Chi tiết hóa đơn được lấy thành công.", data = result});
        }
    }
}
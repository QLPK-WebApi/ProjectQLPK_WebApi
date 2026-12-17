using System.Formats.Asn1;
using App_QLPK.Application.Common;
using App_QLPK.Application.DTO;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Application.Interfaces.Services;
using App_QLPK.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Services;


public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepo;

    public InvoiceService(IInvoiceRepository invoiceRepo)
        => _invoiceRepo = invoiceRepo;

    

    public async Task<List<InvoiceDTO>> GetAllAsync(CancellationToken ct = default)
    {
        var invoices = await _invoiceRepo.GetAll()
                        .Select(i => new InvoiceDTO
                        {
                            Id = i.Id,
                            InvoiceNumber = i.InvoiceNumber,
                            PatientId = i.PatientId,
                            AppointmentId = i.AppointmentId,
                            TotalPrice = i.TotalPrice,
                            Status = i.Status,
                            CreatedAt = i.CreatedAt
                        }).ToListAsync(ct);

        return invoices;
    }

    public async Task<InvoiceDetailDTO> GetInvoiceDetailAsync(int id, CancellationToken ct = default)
    {
        var invoice = await _invoiceRepo.GetByIdAsync(id, ct);

        if (invoice is null)
            throw new AppException("Không tìm thấy hóa đơn.");

        var result = new InvoiceDetailDTO
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            PatientName = invoice.Patient.User.FullName,
            TotalPrice = invoice.TotalPrice,
            CreatedAt = invoice.CreatedAt,
        };

        return result;
    }


    public async Task ConfirmPaymentAsync(int id, CancellationToken ct = default)
    {
        await _invoiceRepo.GetByIdAsync(id,ct);
    }
}
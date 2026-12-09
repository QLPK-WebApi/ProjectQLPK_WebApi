using App_QLPK.Application.DTO;

namespace App_QLPK.Application.Interfaces.Services;

public interface IInvoiceService
{
    Task<List<InvoiceDTO>> GetAllAsync(CancellationToken ct = default);

    Task ConfirmPaymentAsync(int id, CancellationToken ct = default);

    Task<InvoiceDetailDTO> GetInvoiceDetailAsync(int id, CancellationToken ct = default);
}
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;


public interface IInvoiceRepository : IRepository<Invoice>
{
    Task ConfirmPaymentAsync(int id, CancellationToken ct = default);

    Task<Invoice?> GetInvoiceDetailAsync(int id, CancellationToken ct = default);

}
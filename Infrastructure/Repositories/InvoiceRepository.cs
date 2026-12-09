using App_QLPK.Application.Common;
using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;


public class InvoiceRepository : RepositoryBase<Invoice>,IInvoiceRepository
{
    
    public InvoiceRepository(QlpkDbContext context) : base(context)
    {}

    public async Task ConfirmPaymentAsync(int id, CancellationToken ct = default)
    {
        var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id, ct);

        if(invoice == null)
            throw new AppException("Không tìm thấy hóa đơn.");
        
        if (invoice.Status == Domain.Enums.InvoiceStatus.Paid)
            throw new AppException("Hóa đơn đã được thanh toán.");

        invoice.Status = Domain.Enums.InvoiceStatus.Paid;

        await _context.SaveChangesAsync(ct);
        
    }

    public async Task<Invoice?> GetInvoiceDetailAsync(int id, CancellationToken ct = default)
    {
        return await _context.Invoices
                        .Include(i => i.Patient)
                            .ThenInclude(p => p.User)
                        .FirstOrDefaultAsync(i => i.Id == id, ct);
 
    }
}
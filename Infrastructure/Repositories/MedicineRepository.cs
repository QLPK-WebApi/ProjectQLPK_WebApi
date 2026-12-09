using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using App_QLPK.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Application.Interfaces.Repositories;

public class MedicineRepository : RepositoryBase<Medicine>, IMedicineRepository
{
    public MedicineRepository(QlpkDbContext context) : base(context) {}

    public Task<bool> ExistsAsync(string name, CancellationToken ct = default)
    {
        return _context.Medicines.AnyAsync(m => m.Name == name, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<Medicine>> SearchAsync(string keyword, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return new List<Medicine>();
        
        return await _context.Medicines
                    .AsNoTracking()
                    .Where(m => m.Name.Contains(keyword))
                    .ToListAsync(ct);
    }
}
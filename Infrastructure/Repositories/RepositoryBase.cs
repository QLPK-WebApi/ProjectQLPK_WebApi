using App_QLPK.Application.Interfaces;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;

public class RepositoryBase<T> : IRepository<T> where T : BaseEntity
{
    protected readonly QlpkDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public RepositoryBase(QlpkDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public Task AddAsync(T entity, CancellationToken ct = default)
    {
        return _dbSet.AddAsync(entity, ct).AsTask();
    }


    public void DeleteAsync(T entity)
        => _dbSet.Remove(entity);
    
    public  Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _dbSet.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<List<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await  _context.Set<T>()
                        .AsNoTracking()
                        .ToListAsync(ct);
    }

    public IQueryable<T> GetAll()
    {
        return _dbSet.AsNoTracking();
    }
}








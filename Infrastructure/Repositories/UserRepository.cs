

using App_QLPK.Application.Interfaces.Repositories;
using App_QLPK.Domain.Entities;
using App_QLPK.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App_QLPK.Infrastructure.Repositories;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public UserRepository(QlpkDbContext context) : base(context)
    {
    }


    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        return _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username, ct);
    }

    public async Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string? keyword, CancellationToken ct = default)
    {
        IQueryable<User> query = _context.Users
        .AsNoTracking()
        .Include(u => u.Role)
        .Where(u => !u.IsDeleted);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim();
            query = query.Where(u => u.Username.Contains(k) || u.FullName.Contains(k));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.Id)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public Task SaveChangedAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);


    public async Task<User?> GetDetailByIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Users.Include(u => u.Role)
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(u => u.Id == userId, ct);
    }

    public async Task<User?> UpdateUserRole(User user, string? roleName, CancellationToken ct = default)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName, ct);
        if (role is null)
            return null;
        

        var existed = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id, ct);
        if (existed is null)
            return null;

        existed.RoleId = role.Id;

        await _context.SaveChangesAsync(ct);

        return existed;
    }
}






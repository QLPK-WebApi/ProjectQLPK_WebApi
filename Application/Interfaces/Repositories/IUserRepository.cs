
using App_QLPK.Application.DTO;
using App_QLPK.Domain.Entities;

namespace App_QLPK.Application.Interfaces.Repositories;



public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);


    
    Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, string? keyword, CancellationToken ct = default);

    Task SaveChangedAsync(CancellationToken ct = default);

    Task<User?> GetDetailByIdAsync(int userId, CancellationToken ct = default);

    Task<User?> UpdateUserRole(User user, string? roleName, CancellationToken ct = default);

}













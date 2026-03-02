using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShopDev.Application.Interfaces
{
    public interface IUserBaseService
    {
        Task<UserBase?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<UserBase?> GetByUserAcctAsync(string userAcct, CancellationToken ct = default);
        Task<List<UserUserRole>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default);
        Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> roleIds, CancellationToken ct = default);
        Task<PaginationResponse<UserBase>> GetAllAsync(int page, int limit,SortByRequest sortBy, CancellationToken ct = default);
        Task<UserBase> AddAsync(UserBase entity, CancellationToken ct = default);
        Task<UserBase> CreateWithRoles(UserBase entity, List<string> roleNames, CancellationToken ct = default);
        Task<UserBase> UpdateAsync(UserBase entity, CancellationToken ct = default);
        Task<bool> DeleteAsync(long id, CancellationToken ct = default);
    }
}

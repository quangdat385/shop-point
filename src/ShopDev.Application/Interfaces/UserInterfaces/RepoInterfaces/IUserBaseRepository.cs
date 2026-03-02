using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShopDev.Application.Interfaces
{
   
    public interface IUserBaseRepository
    {
        Task<UserBase?> GetUserByUserAccountAsync(string userAccount, CancellationToken ct = default);
        Task<List<UserUserRole>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default);
        Task<UserBase> CreateUserWithRolesAsync(UserBase user, List<string> roleNames, CancellationToken ct = default);
        Task<UserBase> UpdateAsync(UserBase entity, CancellationToken ct = default);
        Task<UserBase?> GetUserByIdAsync(long userId, CancellationToken ct = default); // added new method
        Task<UserBase> CreateAsync(UserBase entity, CancellationToken ct = default); // added new method
        Task<bool> DeleteAsync(long id, CancellationToken ct = default);
        Task<PaginationResponse<UserBase>> GetAllAsync(int page,int limit,SortByRequest sortBy, CancellationToken ct = default);
        Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> roleIds, CancellationToken ct = default);
    }
}

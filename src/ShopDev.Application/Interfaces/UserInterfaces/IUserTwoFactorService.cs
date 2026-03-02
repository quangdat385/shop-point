using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShopDev.Application.Interfaces
{
    public interface IUserTwoFactorService
    {
        Task<UserTwoFactor?> GetByIdAsync(long id,CancellationToken ct);
        Task<UserTwoFactor?> GetByUserIdAsync(long userId, CancellationToken ct = default);
        Task<PaginationResponse<UserTwoFactor>> GetAllAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct);
        Task<UserTwoFactor> AddAsync(UserTwoFactor entity, CancellationToken ct);
        Task<UserTwoFactor> UpdateAsync(UserTwoFactor entity, CancellationToken ct);
        Task<bool> DeleteAsync(long id, CancellationToken ct);
    }
}

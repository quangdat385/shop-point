namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IUserTwoFactorRepository
    {
        Task<UserTwoFactor?> GetByIdAsync(long id, CancellationToken ct= default);
        Task<UserTwoFactor?> GetByUserIdAsync(long userId, CancellationToken ct= default);
        Task<PaginationResponse<UserTwoFactor>> GetAllAsync(int page, int limit,SortByRequest sortBy, CancellationToken ct = default);
        Task<UserTwoFactor> AddAsync(UserTwoFactor userTwoFactor, CancellationToken ct= default);
        Task<UserTwoFactor> UpdateAsync(UserTwoFactor userTwoFactor, CancellationToken ct = default);
        Task<bool> DeleteAsync(long id, CancellationToken ct= default);
    }
}

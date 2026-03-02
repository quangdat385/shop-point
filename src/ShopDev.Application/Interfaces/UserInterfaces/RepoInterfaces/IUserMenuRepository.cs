namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IUserMenuRepository
    {
        Task<UserMenu?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserMenu?> GetByMenuNameAsync(string menuName, CancellationToken cancellationToken = default);
        Task<UserMenu?> GetByMenuPidAsync(string menuPid, CancellationToken cancellationToken = default);
        Task<UserMenu?> GetByMenuPrefixAsync(string menuPrefix, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserMenu>> GetByUserCreatedAsync(long userCreated, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserMenu>> GetAllAsync(int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<UserMenu> AddAsync(UserMenu userMenu, CancellationToken cancellationToken = default);
        Task<UserMenu> UpdateAsync(UserMenu userMenu, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
    }
}

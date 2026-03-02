namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IUserRoleRepository
    {
        Task<UserRole?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserRole?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default);
        Task<List<UserRole>> GetByUserCreated(long userCreated, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<List<UserRole>> GetAllAsync(SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<List<UserRole>> GetByIdsAsync(List<long> ids, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<UserRole> AddAsync(UserRole entity, CancellationToken cancellationToken = default);
        Task<UserRole> UpdateAsync(UserRole entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
    }
}

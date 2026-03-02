namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;
        public UserRoleService(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }
        public async Task<UserRole?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _userRoleRepository.GetByIdAsync(id, ct);
        }
        public async Task<List<UserRole>> GetAllAsync(SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userRoleRepository.GetAllAsync(sortBy, ct);
        }
        public async Task<List<UserRole>> GetByIdsAsync(List<long> ids, SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userRoleRepository.GetByIdsAsync(ids, sortBy, ct);
        }
        public async Task<UserRole?> GetByNameAsync(string roleName, CancellationToken ct =default)
        {
            return await _userRoleRepository.GetByNameAsync(roleName, ct);
        }
        public async Task<List<UserRole>> GetByUserCreated(long userCreated, SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userRoleRepository.GetByUserCreated(userCreated, sortBy, ct);
        }
        public async Task<UserRole> AddAsync(UserRole entity, CancellationToken ct = default)
        {
            return await _userRoleRepository.AddAsync(entity, ct);
        }
        public async Task<UserRole> UpdateAsync(UserRole entity, CancellationToken ct = default)
        {
            return await _userRoleRepository.UpdateAsync(entity, ct);
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _userRoleRepository.DeleteAsync(id, ct);
        }
    }
}

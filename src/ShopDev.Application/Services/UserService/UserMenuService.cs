namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public class UserMenuService : IUserMenuService
    {
        private readonly IUserMenuRepository _userMenuRepository;
        public UserMenuService(IUserMenuRepository userMenuRepository)
        {
            _userMenuRepository = userMenuRepository;
        }
        public async Task<UserMenu?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetByIdAsync(id, ct);
        }
        public async Task<PaginationResponse<UserMenu>> GetAllAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetAllAsync(page, limit, sortBy, ct);
        }
        public async Task<UserMenu?> GetByMenuNameAsync(string menuName, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetByMenuNameAsync(menuName, ct);
        }
        public async Task<UserMenu?> GetByMenuPidAsync(string menuPid, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetByMenuPidAsync(menuPid, ct);
        }
        public async Task<UserMenu?> GetByMenuPrefixAsync(string menuPrefix, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetByMenuPrefixAsync(menuPrefix, ct);
        }
        public async Task<PaginationResponse<UserMenu>> GetByUserCreatedAsync(long userCreated, int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userMenuRepository.GetByUserCreatedAsync(userCreated, page, limit, sortBy, ct);
        }
        public async Task<UserMenu> AddAsync(UserMenu entity, CancellationToken ct = default)
        {
            return await _userMenuRepository.AddAsync(entity, ct);
        }
        public async Task<UserMenu> UpdateAsync(UserMenu entity, CancellationToken ct = default)
        {
            return await _userMenuRepository.UpdateAsync(entity, ct);
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _userMenuRepository.DeleteAsync(id, ct);
        }
    }
}

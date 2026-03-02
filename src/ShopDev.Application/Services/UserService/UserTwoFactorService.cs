namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    public class UserTwoFactorService : IUserTwoFactorService
    {
        private readonly IUserTwoFactorRepository _userTwoFactorRepository;
        public UserTwoFactorService(IUserTwoFactorRepository userTwoFactorRepository)
        {
            _userTwoFactorRepository = userTwoFactorRepository;
        }
        public async Task<UserTwoFactor?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.GetByIdAsync(id, ct);
        }
        public async Task<UserTwoFactor?> GetByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.GetByUserIdAsync(userId, ct);
        }
        public async Task<PaginationResponse<UserTwoFactor>> GetAllAsync(int page, int limit,SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.GetAllAsync(page, limit,sortBy, ct);
        }
        public async Task<UserTwoFactor> AddAsync(UserTwoFactor entity, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.AddAsync(entity, ct);
        }
        public async Task<UserTwoFactor> UpdateAsync(UserTwoFactor entity, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.UpdateAsync(entity, ct);
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _userTwoFactorRepository.DeleteAsync(id, ct);
        }
    }

}

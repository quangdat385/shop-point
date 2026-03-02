namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class UserInfoService : IUserInfoService
    {
        private readonly IUserInfoRepository _userInfoRepository;
        public UserInfoService(IUserInfoRepository userInfoRepository)
        {
            _userInfoRepository = userInfoRepository;
        }
        public async Task<UserInfo?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _userInfoRepository.GetByIdAsync(id, ct);
        }
        public async Task<PaginationResponse<UserInfo>> GetListUserInfo(int page, int limit, bool isAuthencation, SortByRequest sortBy, CancellationToken ct = default)
        {
            return await _userInfoRepository.GetListUserInfo(page, limit, isAuthencation, sortBy, ct);
        }
        public async Task<UserInfo?> GetByAccountAsync(string userAccount, CancellationToken ct = default)
        {
            return await _userInfoRepository.GetByAccountAsync(userAccount, ct);
        }
        public async Task<UserInfo> CreateAsync(UserInfo userInfo, CancellationToken ct = default)
        {
            return await _userInfoRepository.CreateAsync(userInfo, ct);
        }
        public async Task<UserInfo> UpdateAsync(UserInfo userInfo, CancellationToken ct = default)
        {
            return await _userInfoRepository.UpdateAsync(userInfo, ct);
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _userInfoRepository.DeleteAsync(id, ct);
        }
        public async Task<List<UserInfo>> SearchByNicknameAsync(string nickname, int page = 1, int limit = 10, CancellationToken ct = default)
        {
            return await _userInfoRepository.SearchByNicknameAsync(nickname, page, limit, ct);
        }
    }
}

namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IUserInfoRepository
    {
        Task<UserInfo?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<PaginationResponse<UserInfo>> GetListUserInfo(int page, int limit, bool isAuthentication, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserInfo?> GetByAccountAsync(string userAccount, CancellationToken ct = default);
        Task<UserInfo> CreateAsync(UserInfo userInfo, CancellationToken ct = default);
        Task<UserInfo> UpdateAsync(UserInfo userInfo, CancellationToken ct = default);
        Task<bool> DeleteAsync(long id, CancellationToken ct = default);
        Task<List<UserInfo>> SearchByNicknameAsync(string nickname, int page = 1, int limit = 10, CancellationToken ct = default);
    }
}

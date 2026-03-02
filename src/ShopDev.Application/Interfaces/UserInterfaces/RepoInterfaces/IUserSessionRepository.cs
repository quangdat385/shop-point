namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IUserSessionRepository
    {
        Task<UserSession?> GetUserSessionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserSession?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default);
        Task<UserSession?> GetByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<List<UserSession>> GetByUserIdAsync(long userId, bool isRevoked, DateTime expireAt, CancellationToken cancellationToken = default);
        Task<List<UserSession>> GetAllByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserSession>> GetListUserSessionAsync(bool isRevoked,int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<UserSession> CreateAsync(UserSession userSession, CancellationToken cancellationToken = default);
        Task<bool> DeleteByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> RevokeUserByIdAndDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<UserSession> UpdateAsync(UserSession userSession, CancellationToken cancellationToken = default);
    }
}

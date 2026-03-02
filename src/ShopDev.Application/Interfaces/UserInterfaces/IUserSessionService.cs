using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ShopDev.Application.Models;

namespace ShopDev.Application.Interfaces
{
    public interface IUserSessionService
    {
        Task<UserSession?> GetUserSessionByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserSession?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default);
        Task<UserSession?> GetByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<List<UserSession>> GetByUserIdAsync(long userId, bool isRevoked, DateTime expireAt, CancellationToken cancellationToken = default);
        Task<List<UserSession>> GetAllByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserSession>> GetListUserSessionAsync(
            bool isRevoked,
            int page,
            int limit,
            SortByRequest sortBy,
            CancellationToken cancellationToken = default);
        Task<(bool ok, string refreshToken)> CheckLoginOk(
            long userId,
            string deviceId,
            string ipAddress,
            string refreshToken,
            string jti,
            CancellationToken cancellationToken = default);
        Task<UserSession> CreateAsync(UserSession userSession, CancellationToken cancellationToken = default);
        Task<UserSession> UpdateAsync(UserSession userSession, CancellationToken cancellationToken = default);
        Task<bool> LogoutAsync(long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserSessionAsync(long id, CancellationToken cancellationToken = default);
    }
}

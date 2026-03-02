namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public class UserSessionService : IUserSessionService
    {
        private readonly IUserSessionRepository _userSessionRepository;
        private readonly ICacheService _cache;

        public UserSessionService(IUserSessionRepository userSessionRepository, ICacheService cache)
        {
            _userSessionRepository = userSessionRepository;
            _cache = cache;
        }
        public async Task<UserSession?> GetUserSessionByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetUserSessionByIdAsync(id, cancellationToken);
        }
        public async Task<UserSession?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetByJtiAsync(jti, cancellationToken);
        }
        public async Task<UserSession?> GetByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetByDeviceIdAsync(userId, deviceId, cancellationToken);
        }
        public async Task<List<UserSession>> GetByUserIdAsync(long userId, bool isRevoked, DateTime expireAt, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetByUserIdAsync(userId, isRevoked, expireAt, cancellationToken);
        }
        public async Task<List<UserSession>> GetAllByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetAllByUserIdAsync(userId, isRevoked, cancellationToken);
        }
        public async Task<PaginationResponse<UserSession>> GetListUserSessionAsync(
            bool isRevoked, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            return await _userSessionRepository.GetListUserSessionAsync(isRevoked, page, limit, sortBy, cancellationToken);
        }
        public async Task<UserSession> CreateAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            UserSession createdSession = await _userSessionRepository.CreateAsync(userSession, cancellationToken);
            var cacheKey = $"user:session:{createdSession.UserId}_{createdSession.DeviceId}";
            await _cache.SetAsync(cacheKey, createdSession, TimeSpan.FromMinutes(30));
            return createdSession;
        }
        public async Task<UserSession> UpdateAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            var updatedSession = await _userSessionRepository.UpdateAsync(userSession, cancellationToken);
            return updatedSession;
        }
        public async Task<(bool ok, string refreshToken)> CheckLoginOk(
            long userId,
            string deviceId,
            string ipAddress,
            string refreshToken,
            string jti,
            CancellationToken cancellationToken = default)
        {
            var cacheKey = $"user:session:{userId}_{deviceId}";
            var cachedSession = await _cache.GetAsync<UserSession>(cacheKey, cancellationToken);
            if (cachedSession != null && !cachedSession.IsRevoked && cachedSession.ExpireAt > DateTime.UtcNow)
            {
                return (true, cachedSession.RefreshToken);
            }
            var userSession = await _userSessionRepository.GetByDeviceIdAsync(userId, deviceId, cancellationToken);
            if (userSession != null && !userSession.IsRevoked && userSession.ExpireAt > DateTime.UtcNow)
            {
                await _cache.SetAsync(cacheKey, userSession, TimeSpan.FromMinutes(15), cancellationToken);
                return (true, userSession.RefreshToken);
            }
            if (cachedSession == null && userSession != null && userSession.IsRevoked)
            {
                userSession.IsRevoked = false;
                userSession.IpAddress = ipAddress;
                userSession.Jti = jti;
                await _userSessionRepository.UpdateAsync(userSession, cancellationToken);
                await _cache.SetAsync(cacheKey, userSession, TimeSpan.FromMinutes(15), cancellationToken);
                return (false, userSession.RefreshToken);
            }
            UserSession newUserSession = new UserSession
            {
                UserId = userId,
                Jti = jti,
                IpAddress = ipAddress,
                RefreshToken = refreshToken,
                IsRevoked = false,
                DeviceId = deviceId,
                ExpireAt = DateTime.Now.AddDays(7),
            };
            await _userSessionRepository.CreateAsync(newUserSession, cancellationToken);
            await _cache.SetAsync(cacheKey, newUserSession, TimeSpan.FromMinutes(15), cancellationToken);
            return (false, newUserSession.RefreshToken);
        }
        public async Task<bool> LogoutAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            var result = await _userSessionRepository.RevokeUserByIdAndDeviceIdAsync(userId, deviceId, cancellationToken);
            if (result)
            {
                var cacheKey = $"user:session:{userId}_{deviceId}";
                await _cache.RemoveAsync(cacheKey, cancellationToken);
            }
            return result;
        }
        public async Task<bool> DeleteUserSessionAsync(long id, CancellationToken cancellationToken = default)
        {
            var userSession = await _userSessionRepository.GetUserSessionByIdAsync(id, cancellationToken);
            if (userSession == null)
            {
                return false;
            }
            var result = await _userSessionRepository.DeleteByIdAsync(id, cancellationToken);
            if (result)
            {
                var cacheKey = $"user:session:{userSession.UserId}_{userSession.DeviceId}";
                await _cache.RemoveAsync(cacheKey, cancellationToken);
                return true;
            }
            return false;

        }
    }
}

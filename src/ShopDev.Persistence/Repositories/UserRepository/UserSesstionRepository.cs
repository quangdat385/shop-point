namespace ShopDev.Persistence.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly AppDbContext _db;
        public UserSessionRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserSession?> GetUserSessionByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.UserSessions.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<UserSession?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default)
        {
            return await _db.UserSessions.FirstOrDefaultAsync(us => us.Jti == jti, cancellationToken);
        }
        public async Task<UserSession?> GetByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            return await _db.UserSessions
                .Where(s => s.UserId == userId && s.DeviceId == deviceId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<List<UserSession>> GetByUserIdAsync(long userId, bool isRevoked, DateTime expireAt, CancellationToken cancellationToken = default)
        {
            return await _db.UserSessions
                .Where(s => s.UserId == userId && s.IsRevoked == isRevoked && s.ExpireAt > expireAt)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<UserSession>> GetAllByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default)
        {
            return await _db.UserSessions
                .Where(us => us.UserId == userId && us.IsRevoked == isRevoked)
                .ToListAsync(cancellationToken);
        }
        public async Task<PaginationResponse<UserSession>> GetListUserSessionAsync(
            bool isRevoked, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.UserSessions.AsQueryable();

            if (isRevoked)
            {
                query = query.Where(us => us.IsRevoked);
            }
            if (sortBy != null)
            {
                IOrderedQueryable<UserSession>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(us => us.Id) : query.OrderByDescending(us => us.Id))
                            : (ascending ? ordered.ThenBy(us => us.Id) : ordered.ThenByDescending(us => us.Id));
                        break;
                    case "UserId":
                        ordered = ordered == null
                             ? (ascending ? query.OrderBy(us => us.UserId) : query.OrderByDescending(us => us.UserId))
                             : (ascending ? ordered.ThenBy(us => us.UserId) : ordered.ThenByDescending(us => us.UserId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                                ? (ascending ? query.OrderBy(us => us.CreatedAt) : query.OrderByDescending(us => us.CreatedAt))
                                : (ascending ? ordered.ThenBy(us => us.CreatedAt) : ordered.ThenByDescending(us => us.CreatedAt));
                        break;
                    default:

                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(us => us.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }

            var items = await query.ToListAsync(cancellationToken);
            var totalPages = limit > 0 ? (int)System.Math.Ceiling(totalItems / (double)limit) : 1;
            return new PaginationResponse<UserSession>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }
        public async Task<UserSession> CreateAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            _db.UserSessions.Add(userSession);
            await _db.SaveChangesAsync(cancellationToken);
            return userSession;
        }
        public async Task<UserSession> UpdateAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            _db.UserSessions.Update(userSession);
            await _db.SaveChangesAsync(cancellationToken);
            return userSession;
        }
        public async Task<bool> DeleteByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var userSession = await _db.UserSessions.FindAsync(new object[] { id }, cancellationToken);
            if (userSession == null)
            {
                return false;
            }
            _db.UserSessions.Remove(userSession);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> RevokeUserByIdAndDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            try
            {
                var userSession = await _db.UserSessions
                    .Where(s => s.UserId == userId && s.DeviceId == deviceId)
                    .FirstOrDefaultAsync(cancellationToken);
                if (userSession == null)
                {
                    return false;
                }
                userSession.IsRevoked = true;
                userSession.LastUsedAt = System.DateTime.UtcNow;
                _db.UserSessions.Update(userSession);
                await _db.SaveChangesAsync(cancellationToken);

                return true;
            }
            catch
            {

                return false;
            }
        }
    }
}

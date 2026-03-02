namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;
    public class UserInfoRepositoy : IUserInfoRepository
    {
        private readonly AppDbContext _db;
        public UserInfoRepositoy(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserInfo?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.UserInfos.FindAsync(new object[] { id }, ct);
        }
        public async Task<PaginationResponse<UserInfo>> GetListUserInfo(int page, int limit, bool isAuthentication, SortByRequest sortBy, CancellationToken ct = default)
        {
            var query = _db.UserInfos.AsQueryable();
            query = query.Where(u => u.UserIsAuthentication == isAuthentication);
            // Apply sorting based on provided SortByRequest[]
            if (sortBy != null)
            {
                IOrderedQueryable<UserInfo>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ui => ui.Id) : query.OrderByDescending(ui => ui.Id))
                           : (ascending ? ordered.ThenBy(ui => ui.Id) : ordered.ThenByDescending(ui => ui.Id));
                        break;
                    case "UserAccount":
                        ordered = ordered == null
                             ? (ascending ? query.OrderBy(ui => ui.UserAccount) : query.OrderByDescending(ui => ui.UserAccount))
                             : (ascending ? ordered.ThenBy(ui => ui.UserAccount) : ordered.ThenByDescending(ui => ui.UserAccount));
                        break;
                    case "UserState":
                        ordered = ordered == null
                             ? (ascending ? query.OrderBy(ui => ui.UserState) : query.OrderByDescending(ui => ui.UserState))
                             : (ascending ? ordered.ThenBy(ui => ui.UserState) : ordered.ThenByDescending(ui => ui.UserState));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                                ? (ascending ? query.OrderBy(ui => ui.CreatedAt) : query.OrderByDescending(ui => ui.CreatedAt))
                                : (ascending ? ordered.ThenBy(ui => ui.CreatedAt) : ordered.ThenByDescending(ui => ui.CreatedAt));
                        break;
                    default:
                        // Unknown field: no-op
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                // Default sort to stable ordering
                query = query.OrderBy(uv => uv.CreatedAt);
            }
            var totalItems = await query.CountAsync(ct);
            // Paging: only apply when limit
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }

            var items = await query.ToListAsync(ct);
            var totalPages = limit > 0 ? (int)Math.Ceiling((double)totalItems / limit) : 1;

            return new PaginationResponse<UserInfo>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
        public async Task<UserInfo?> GetByAccountAsync(string userAccount, CancellationToken ct = default)
        {
            return await _db.UserInfos.FirstOrDefaultAsync(u => u.UserAccount == userAccount, ct);
        }
        public async Task<UserInfo> CreateAsync(UserInfo userInfo, CancellationToken ct = default)
        {
            _db.UserInfos.Add(userInfo);
            await _db.SaveChangesAsync(ct);
            return userInfo;
        }
        public async Task<UserInfo> UpdateAsync(UserInfo userInfo, CancellationToken ct = default)
        {
            _db.UserInfos.Update(userInfo);
            await _db.SaveChangesAsync(ct);
            return userInfo;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            var userInfo = await GetByIdAsync(id, ct);
            if (userInfo == null)
            {
                return false;
            }
            _db.UserInfos.Remove(userInfo);
            await _db.SaveChangesAsync(ct);
            return true;
        }
        public async Task<List<UserInfo>> SearchByNicknameAsync(string nickname, int page = 1, int limit = 10, CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (limit < 1) limit = 10;
            if (limit > 50) limit = 50;

            if (string.IsNullOrWhiteSpace(nickname))
                return new List<UserInfo>();

            var searchTerm = nickname.Trim().ToLower();

            // Query đơn giản hơn để debug
            var query = _db.UserInfos.AsQueryable();

            // Search theo UserNickname hoặc UserAccount
            query = query.Where(u =>
                            (u.UserNickname != null && u.UserNickname.ToLower().Contains(searchTerm)) ||
                            (u.UserAccount != null && u.UserAccount.ToLower().Contains(searchTerm))
                        );

            // Sắp xếp: ưu tiên match từ đầu
            var result = await query
                            .OrderBy(u => u.UserNickname != null && u.UserNickname.ToLower().StartsWith(searchTerm) ? 0 :
                                           u.UserAccount != null && u.UserAccount.ToLower().StartsWith(searchTerm) ? 1 : 2)
                            .ThenBy(u => u.UserNickname ?? u.UserAccount)
                            .Skip((page - 1) * limit)
                            .Take(limit)
                            .ToListAsync(ct);

            return result;
        }
    }
}

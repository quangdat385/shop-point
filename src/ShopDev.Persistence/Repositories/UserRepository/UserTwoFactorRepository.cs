namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class UserTwoFactorRepository : IUserTwoFactorRepository
    {
        private readonly AppDbContext _db;
        public UserTwoFactorRepository(AppDbContext db) { _db = db; }
        public async Task<UserTwoFactor?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.UserTwoFactors.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<UserTwoFactor?> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _db.UserTwoFactors.FirstOrDefaultAsync(utf => utf.UserId == userId, cancellationToken);
        }
        public async Task<PaginationResponse<UserTwoFactor>> GetAllAsync(int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.UserTwoFactors.AsQueryable();
            if (sortBy!=null)
            {
                IOrderedQueryable<UserTwoFactor>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                    {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(utf => utf.Id) : query.OrderByDescending(utf => utf.Id))
                            : (ascending ? ordered.ThenBy(utf => utf.Id) : ordered.ThenByDescending(utf => utf.Id));
                        break;
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(utf => utf.UserId) : query.OrderByDescending(utf => utf.UserId))
                            : (ascending ? ordered.ThenBy(utf => utf.UserId) : ordered.ThenByDescending(utf => utf.UserId));
                        break;
                    case "TwoFactorEmail":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(utf => utf.TwoFactorEmail) : query.OrderByDescending(utf => utf.TwoFactorEmail))
                            : (ascending ? ordered.ThenBy(utf => utf.TwoFactorEmail) : ordered.ThenByDescending(utf => utf.TwoFactorEmail));
                        break;
                    case "TwoFactorPhone":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(utf => utf.TwoFactorPhone) : query.OrderByDescending(utf => utf.TwoFactorPhone))
                            : (ascending ? ordered.ThenBy(utf => utf.TwoFactorPhone) : ordered.ThenByDescending(utf => utf.TwoFactorPhone));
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
                query = query.OrderBy(utf => utf.CreatedAt);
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
            return new PaginationResponse<UserTwoFactor>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }
        public async Task<UserTwoFactor> AddAsync(UserTwoFactor userTwoFactor, CancellationToken cancellationToken = default)
        {
            _db.UserTwoFactors.Add(userTwoFactor);
            await _db.SaveChangesAsync(cancellationToken);
            return userTwoFactor;
        }
        public async Task<UserTwoFactor> UpdateAsync(UserTwoFactor userTwoFactor, CancellationToken
            cancellationToken = default)
            {
                _db.UserTwoFactors.Update(userTwoFactor);
                await _db.SaveChangesAsync(cancellationToken);
                return userTwoFactor;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var userTwoFactor = await _db.UserTwoFactors.FindAsync(new object[] { id }, cancellationToken);
            if (userTwoFactor == null)
            {
                return false;
            }
            _db.UserTwoFactors.Remove(userTwoFactor);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

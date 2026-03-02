using Microsoft.EntityFrameworkCore;
using ShopDev.Application.Interfaces;
using ShopDev.Domain.Entities;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic; // added for List<T>
using ShopDev.Application.Models; // added for SortByRequest

namespace ShopDev.Persistence.Repositories
{
    public class UserBaseRepository : IUserBaseRepository
    {
        private readonly AppDbContext _db;
        public UserBaseRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserBase?> GetUserByUserAccountAsync(string userAccount, CancellationToken ct = default)
        {
            return await _db.UserBases
                .Where(ub => ub.UserAccount == userAccount)
                .Include(ub => ub.Shops)
                .AsNoTracking()
                .FirstOrDefaultAsync(ct);
        }
        public async Task<List<UserUserRole>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _db.UserUserRoles
                .Where(uur => uur.UserId == userId)
                .Include(uur => uur.UserRole!)
                .ThenInclude(ur => ur.RoleMenus)
                .ThenInclude(rm => rm.UserMenu)
                .AsNoTracking()
                .ToListAsync(ct);
        }
        public async Task<UserBase> UpdateAsync(UserBase entity, CancellationToken ct = default)
        {
            _db.UserBases.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }
        public async Task<UserBase> CreateAsync(UserBase entity, CancellationToken ct = default)
        {
            _db.UserBases.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }
        public async Task<UserBase?> GetUserByIdAsync(long userId, CancellationToken ct = default)
        {
            return await _db.UserBases
                .Where(ub => ub.Id == userId)
                .Include(ub => ub.UserRoles)
                .ThenInclude(uur => uur.UserRole!)
                .ThenInclude(ur => ur.RoleMenus)
                .ThenInclude(rm => rm.UserMenu)
                .AsNoTracking()
                .FirstOrDefaultAsync(ct);
        }
        public async Task<UserBase> CreateUserWithRolesAsync(UserBase user, List<string> roleNames, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                // Tạo user
                _db.UserBases.Add(user);
                await _db.SaveChangesAsync(ct);
                UserInfo userInfo = new UserInfo
                {
                    Id = user.Id,
                    UserAccount = user.UserAccount,
                    UserIsAuthentication = true,
                    UserState = 1,
                    UserNickname = user.UserAccount,
                    UserEmail = user.UserAccount
                };
                // Lấy roleIds từ roleNames
                var trimmedRoleNames = roleNames.Select(rn => rn.Trim()).ToList();
                var roles = await _db.UserRoles
                    .Where(r => trimmedRoleNames.Contains(r.RoleName))
                    .ToListAsync(ct);
                var roleIds = roles.Select(r => r.Id).ToList();

                // Gán roles
                var userRoles = roleIds.Distinct().Select(rid => new UserUserRole
                {
                    UserId = user.Id,
                    RoleId = rid
                }).ToList();
                _db.UserUserRoles.AddRange(userRoles);
                _db.UserInfos.Add(userInfo);
                await _db.SaveChangesAsync(ct);

                await tx.CommitAsync(ct);
                return user;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            var user = await _db.UserBases.FindAsync(new object[] { id }, ct);
            if (user == null)
            {
                return false;
            }

            _db.UserBases.Remove(user);
            await _db.SaveChangesAsync(ct);
            return true;
        }
        public async Task<PaginationResponse<UserBase>> GetAllAsync(int page, int limit,SortByRequest sortBy, CancellationToken ct = default)
        {
            var query = _db.UserBases.AsQueryable();
            query = query.Include(ub => ub.UserRoles).ThenInclude(uur => uur.UserRole); // corrected to assign to query
            // Apply sorting
            if (sortBy != null)
            {
                IOrderedQueryable<UserBase>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "UserAccount":
                        ordered= ordered == null
                            ? (ascending ? query.OrderBy(u => u.UserAccount) : query.OrderByDescending(u => u.UserAccount))
                            : (ascending ? ordered.ThenBy(u => u.UserAccount) : ordered.ThenByDescending(u => u.UserAccount));
                        break;
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(u => u.Id) : query.OrderByDescending(u => u.Id))
                            : (ascending ? ordered.ThenBy(u => u.Id) : ordered.ThenByDescending(u => u.Id));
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
                query = query.OrderBy(u => u.CreatedAt); // Default sorting
            }
            var totalItems = await query.CountAsync(ct);
            // Apply pagination
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var items = await query.ToListAsync(ct);
            var totalPages = (int)Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<UserBase>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }
        public async Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> roleIds, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
                {
                var existingRoles = _db.UserUserRoles.Where(uur => uur.UserId == userId);
                var rolesToRemove = existingRoles.Where(uur => roleIds.Contains(uur.RoleId));
                _db.UserUserRoles.RemoveRange(rolesToRemove);
                var newUserRoles = roleIds.Distinct().Select(rid => new UserUserRole
                {
                    UserId = userId,
                    RoleId = rid
                }).ToList();
                _db.UserUserRoles.AddRange(newUserRoles);
                await _db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return newUserRoles; // changed to return the entire list
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}

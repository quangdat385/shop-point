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

    public class UserMenuRepository : IUserMenuRepository
    {
        private readonly AppDbContext _db;
        public UserMenuRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserMenu?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.UserMenus.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<UserMenu?> GetByMenuNameAsync(string menuName, CancellationToken cancellationToken = default)
        {
            return await _db.UserMenus.FirstOrDefaultAsync(um => um.MenuName == menuName, cancellationToken);
        }
        public async Task<UserMenu?> GetByMenuPidAsync(string menuPid, CancellationToken cancellationToken = default)
        {
            return await _db.UserMenus.FirstOrDefaultAsync(um => um.MenuPid == menuPid, cancellationToken);
        }
        public async Task<UserMenu?> GetByMenuPrefixAsync(string menuPrefix, CancellationToken cancellationToken = default)
        {
            return await _db.UserMenus.FirstOrDefaultAsync(um => um.MenuPrefix == menuPrefix, cancellationToken);
        }
        public async Task<PaginationResponse<UserMenu>> GetByUserCreatedAsync(long userCreated, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.UserMenus.AsQueryable();
            query = query.Where(um => um.UserCreated == userCreated);
            if (sortBy != null)
            {
                IOrderedQueryable<UserMenu>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.Id) : query.OrderByDescending(x => x.Id))
                            : (ascending ? ordered.ThenBy(x => x.Id) : ordered.ThenByDescending(x => x.Id));
                        break;
                    case "MenuName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.MenuName) : query.OrderByDescending(x => x.MenuName))
                            : (ascending ? ordered.ThenBy(x => x.MenuName) : ordered.ThenByDescending(x => x.MenuName));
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
                query = query.OrderBy(x => x.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            return new PaginationResponse<UserMenu>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<UserMenu>> GetAllAsync(int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.UserMenus.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<UserMenu>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.Id) : query.OrderByDescending(x => x.Id))
                            : (ascending ? ordered.ThenBy(x => x.Id) : ordered.ThenByDescending(x => x.Id));
                        break;
                    case "MenuName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.MenuName) : query.OrderByDescending(x => x.MenuName))
                            : (ascending ? ordered.ThenBy(x => x.MenuName) : ordered.ThenByDescending(x => x.MenuName));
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
                query = query.OrderBy(x => x.CreatedAt);

            }
            var totalItems = await query.CountAsync(cancellationToken);
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            var items = await query.ToListAsync(cancellationToken);
            return new PaginationResponse<UserMenu>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }

        public async Task<UserMenu> UpdateAsync(UserMenu userMenu, CancellationToken cancellationToken = default)
        {
            _db.UserMenus.Update(userMenu);
            await _db.SaveChangesAsync(cancellationToken);
            return userMenu;
        }
        public async Task<UserMenu> AddAsync(UserMenu userMenu, CancellationToken cancellationToken = default)
        {
            _db.UserMenus.Add(userMenu);
            await _db.SaveChangesAsync(cancellationToken);
            return userMenu;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var userMenu = await _db.UserMenus.FindAsync(new object[] { id }, cancellationToken);
            if (userMenu == null)
            {
                return false;
            }
            _db.UserMenus.Remove(userMenu);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

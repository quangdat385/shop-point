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
    public class ShopManagerRepository : IShopManagerRepository
    {
        private readonly AppDbContext _db;
        public ShopManagerRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ShopManager?> GetShopManagerByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.ShopManagers
                .Where(sm => sm.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<ShopManager?> CheckShopManagerExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.ShopManagers
                .Where(sm => sm.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<ShopManager>> GetAllShopManagersAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ShopManagers.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<ShopManager>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sm => sm.Id) : query.OrderByDescending(sm => sm.Id))
                            : (ascending ? ordered.ThenBy(sm => sm.Id) : ordered.ThenByDescending(sm => sm.Id));
                        break;
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sm => sm.UserId) : query.OrderByDescending(sm => sm.UserId))
                            : (ascending ? ordered.ThenBy(sm => sm.UserId) : ordered.ThenByDescending(sm => sm.UserId));
                        break;
                    case "ShopId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sm => sm.ShopId) : query.OrderByDescending(sm => sm.ShopId))
                            : (ascending ? ordered.ThenBy(sm => sm.ShopId) : ordered.ThenByDescending(sm => sm.ShopId));
                        break;
                    // Add more fields as necessary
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
                query = query.OrderBy(sm => sm.CreatedAt);
            }
            var totalItems = await query!.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<ShopManager>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<ShopManager> AddShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default)
        {
            _db.ShopManagers.Add(shopManager);
            await _db.SaveChangesAsync(cancellationToken);
            return shopManager;
        }
        public async Task<List<ShopManager>> AddShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default)
        {
            _db.ShopManagers.AddRange(shopManagers);
            await _db.SaveChangesAsync(cancellationToken);
            return shopManagers;
        }
        public async Task<ShopManager> UpdateShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default)
        {
            _db.ShopManagers.Update(shopManager);
            await _db.SaveChangesAsync(cancellationToken);
            return shopManager;
        }
        public async Task<List<ShopManager>> UpdateShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default)
        {
            _db.ShopManagers.UpdateRange(shopManagers);
            await _db.SaveChangesAsync(cancellationToken);
            return shopManagers;
        }
        public async Task<bool> DeleteShopManagerAsync(long id, CancellationToken cancellationToken = default)
        {
            var shopManager = await _db.ShopManagers.FindAsync(new object[] { id }, cancellationToken);
            if (shopManager == null)
            {
                return false;
            }
            _db.ShopManagers.Remove(shopManager);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

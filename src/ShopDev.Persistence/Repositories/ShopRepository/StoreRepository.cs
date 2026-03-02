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
    public class StoreRepository : IStoreRepository
    {
        private readonly AppDbContext _db;
        public StoreRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Store?> GetStoreByIdAsync(long id, int status, bool isDeleted, CancellationToken cancellationToken = default)
        {
            return await _db.Stores
                .Where(s => s.Id == id && s.Status == status && s.IsDeleted == isDeleted)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Store?> CheckStoreExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Stores
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Store>> GetAllStoresAsync(
            int status,
            bool isDeleted,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Stores.AsQueryable();
            query = query.Where(s => s.Status == status && s.IsDeleted == isDeleted);
            // Apply sorting
            if (sortBy != null)
            {
                IOrderedQueryable<Store>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.Id) : query.OrderByDescending(s => s.Id))
                            : (ascending ? ordered.ThenBy(s => s.Id) : ordered.ThenByDescending(s => s.Id));
                        break;
                    case "StoreName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.StoreName) : query.OrderByDescending(s => s.StoreName))
                            : (ascending ? ordered.ThenBy(s => s.StoreName) : ordered.ThenByDescending(s => s.StoreName));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.CreatedAt) : query.OrderByDescending(s => s.CreatedAt))
                            : (ascending ? ordered.ThenBy(s => s.CreatedAt) : ordered.ThenByDescending(s => s.CreatedAt));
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
                query = query.OrderBy(s => s.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            return new PaginationResponse<Store>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Store> AddStoreAsync(Store store, CancellationToken cancellationToken = default)
        {
            _db.Stores.Add(store);
            await _db.SaveChangesAsync(cancellationToken);
            return store;
        }
        public async Task<List<Store>> AddStoresAsync(List<Store> stores, CancellationToken cancellationToken = default)
        {
            _db.Stores.AddRange(stores);
            await _db.SaveChangesAsync(cancellationToken);
            return stores;
        }
        public async Task<Store> UpdateStoreAsync(Store store, CancellationToken cancellationToken = default)
        {
            _db.Stores.Update(store);
            await _db.SaveChangesAsync(cancellationToken);
            return store;
        }
        public async Task<List<Store>> UpdateStoresAsync(List<Store> stores, CancellationToken cancellationToken = default)
        {
            _db.Stores.UpdateRange(stores);
            await _db.SaveChangesAsync(cancellationToken);
            return stores;
        }
        public async Task<bool> DeleteStoreAsync(long id, CancellationToken cancellationToken = default)
        {
            var store = await _db.Stores.FindAsync(new object[] { id }, cancellationToken);
            if (store == null)
            {
                return false;
            }
            if (!store.IsDeleted)
            {
                return false;
            }
            _db.Stores.Remove(store);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> SoftDeleteStoreAsync(long id, CancellationToken cancellationToken = default)
        {
            var store = await _db.Stores.FindAsync(new object[] { id }, cancellationToken);
            if (store == null)
            {
                return false;
            }
            if (store.IsDeleted)
            {
                return true;
            }
            store.IsDeleted = true;
            _db.Stores.Update(store);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}



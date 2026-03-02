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
    public class InventoryRepository : IInventoryRepository
    {
        private readonly AppDbContext _db;
        public InventoryRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Inventory?> GetInventoryByProductSkuShopAsync(long productId, long skuId, long shopId, CancellationToken cancellationToken = default)
        {
            return await _db.Inventories
                .Where(i => i.ProductId == productId && i.SkuId == skuId && i.ShopId == shopId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Inventory?> GetInventoryByIdAsync(long inventoryId, CancellationToken cancellationToken = default)
        {
            return await _db.Inventories
                .Where(i => i.Id == inventoryId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Inventory?> CheckInventoryExist(long inventoryId, CancellationToken cancellationToken = default)
        {
            return await _db.Inventories
                .Where(i => i.Id == inventoryId)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Inventory?> GetInventoryBySkuId(long skuId, CancellationToken cancellationToken = default)
        {
            return await _db.Inventories
                .Where(i => i.SkuId == skuId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Inventory>> GetInventoriesByShopIdAsync(
            long shopId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Inventories.AsQueryable();
            query = query.Where(i => i.ShopId == shopId);
            if (sortBy != null)
            {
                IOrderedQueryable<Inventory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Id) : query.OrderByDescending(i => i.Id))
                            : (ascending ? ordered.ThenBy(i => i.Id) : ordered.ThenByDescending(i => i.Id));
                        break;
                    case "InvenStock":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.InvenStock) : query.OrderByDescending(i => i.InvenStock))
                            : (ascending ? ordered.ThenBy(i => i.InvenStock) : ordered.ThenByDescending(i => i.InvenStock));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt))
                            : (ascending ? ordered.ThenBy(i => i.CreatedAt) : ordered.ThenByDescending(i => i.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            } else
            {
                query = query.OrderByDescending(i => i.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Inventory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<Inventory>> GetInventoriesByStoreIdAsync(
            long storeId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Inventories.AsQueryable();
            query = query.Where(i => i.StoreId == storeId);
            if (sortBy != null)
            {
                IOrderedQueryable<Inventory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Id) : query.OrderByDescending(i => i.Id))
                            : (ascending ? ordered.ThenBy(i => i.Id) : ordered.ThenByDescending(i => i.Id));
                        break;
                    case "InvenStock":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.InvenStock) : query.OrderByDescending(i => i.InvenStock))
                            : (ascending ? ordered.ThenBy(i => i.InvenStock) : ordered.ThenByDescending(i => i.InvenStock));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt))
                            : (ascending ? ordered.ThenBy(i => i.CreatedAt) : ordered.ThenByDescending(i => i.CreatedAt));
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
                query = query.OrderByDescending(i => i.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Inventory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<Inventory>> GetInventoriesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Inventories.AsQueryable();
            query = query.Where(i => i.ProductId == productId);
            if (sortBy != null)
            {
                IOrderedQueryable<Inventory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Id) : query.OrderByDescending(i => i.Id))
                            : (ascending ? ordered.ThenBy(i => i.Id) : ordered.ThenByDescending(i => i.Id));
                        break;
                        case "InvenStock":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(i => i.InvenStock) : query.OrderByDescending(i => i.InvenStock))
                                : (ascending ? ordered.ThenBy(i => i.InvenStock) : ordered.ThenByDescending(i => i.InvenStock));
                            break;
                        case "CreatedAt":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt))
                                : (ascending ? ordered.ThenBy(i => i.CreatedAt) : ordered.ThenByDescending(i => i.CreatedAt));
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
                query = query.OrderByDescending(i => i.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Inventory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Inventory> CreateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default)
        {
            _db.Inventories.Add(inventory);
            await _db.SaveChangesAsync(cancellationToken);
            return inventory;
        }
        public async Task<Inventory> UpdateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default)
        {
            _db.Inventories.Update(inventory);
            await _db.SaveChangesAsync(cancellationToken);
            return inventory;
        }
        public async Task<bool> DeleteInventoryAsync(long inventoryId, CancellationToken cancellationToken = default)
        {
            var inventory = await _db.Inventories.FindAsync(new object[] { inventoryId }, cancellationToken);
            if (inventory == null)
            {
                return false;
            }
            _db.Inventories.Remove(inventory);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}



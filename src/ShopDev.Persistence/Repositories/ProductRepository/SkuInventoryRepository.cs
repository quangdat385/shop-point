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

    public class SkuInventoryRepository : ISkuInventoryRepository
    {
        private readonly AppDbContext _db;

        public SkuInventoryRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<SkuInventory?> GetInventoryByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        }

        public async Task<SkuInventory?> GetInventoryBySkuNoAndLocationAsync(string skuNo, long locationId, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .FirstOrDefaultAsync(i => i.SkuNo == skuNo && i.LocationId == locationId, cancellationToken);
        }

        public async Task<List<SkuInventory>> GetInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .Where(i => i.SkuNo == skuNo)
                .OrderBy(i => i.LocationId)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SkuInventory>> GetInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .Where(i => i.LocationId == locationId)
                .OrderBy(i => i.SkuNo)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<SkuInventory>> GetAllInventoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuInventories.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuInventory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Id) : query.OrderByDescending(i => i.Id))
                            : (ascending ? ordered.ThenBy(i => i.Id) : ordered.ThenByDescending(i => i.Id));
                        break;
                    case "SkuNo":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.SkuNo) : query.OrderByDescending(i => i.SkuNo))
                            : (ascending ? ordered.ThenBy(i => i.SkuNo) : ordered.ThenByDescending(i => i.SkuNo));
                        break;
                    case "LocationId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.LocationId) : query.OrderByDescending(i => i.LocationId))
                            : (ascending ? ordered.ThenBy(i => i.LocationId) : ordered.ThenByDescending(i => i.LocationId));
                        break;
                    case "Stock":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Stock) : query.OrderByDescending(i => i.Stock))
                            : (ascending ? ordered.ThenBy(i => i.Stock) : ordered.ThenByDescending(i => i.Stock));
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
                query = query.OrderBy(i => i.SkuNo).ThenBy(i => i.LocationId);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SkuInventory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<SkuInventory>> GetInventoryBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuInventories.Where(i => i.SkuNo == skuNo).AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuInventory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "LocationId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.LocationId) : query.OrderByDescending(i => i.LocationId))
                            : (ascending ? ordered.ThenBy(i => i.LocationId) : ordered.ThenByDescending(i => i.LocationId));
                        break;
                    case "Stock":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(i => i.Stock) : query.OrderByDescending(i => i.Stock))
                            : (ascending ? ordered.ThenBy(i => i.Stock) : ordered.ThenByDescending(i => i.Stock));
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
                query = query.OrderBy(i => i.LocationId);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SkuInventory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<SkuInventory> AddInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default)
        {
            _db.SkuInventories.Add(inventory);
            await _db.SaveChangesAsync(cancellationToken);

            return inventory;
        }

        public async Task<SkuInventory> UpdateInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default)
        {
            _db.SkuInventories.Update(inventory);
            await _db.SaveChangesAsync(cancellationToken);

            return inventory;
        }

        public async Task<bool> DeleteInventoryAsync(long id, CancellationToken cancellationToken = default)
        {
            var inventory = await _db.SkuInventories.FindAsync(new object[] { id }, cancellationToken);
            if (inventory == null)
            {
                return false;
            }

            _db.SkuInventories.Remove(inventory);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var inventories = await _db.SkuInventories
                .Where(i => i.SkuNo == skuNo)
                .ToListAsync(cancellationToken);
            
            if (inventories.Count == 0)
            {
                return false;
            }

            _db.SkuInventories.RemoveRange(inventories);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            var inventories = await _db.SkuInventories
                .Where(i => i.LocationId == locationId)
                .ToListAsync(cancellationToken);
            
            if (inventories.Count == 0)
            {
                return false;
            }

            _db.SkuInventories.RemoveRange(inventories);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetTotalStockBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .Where(i => i.SkuNo == skuNo)
                .SumAsync(i => i.Stock, cancellationToken);
        }

        public async Task<int> GetInventoryCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuInventories
                .Where(i => i.SkuNo == skuNo)
                .CountAsync(cancellationToken);
        }

        public async Task<bool> UpdateStockAsync(string skuNo, long locationId, int quantityChange, CancellationToken cancellationToken = default)
        {
            var inventory = await _db.SkuInventories
                .FirstOrDefaultAsync(i => i.SkuNo == skuNo && i.LocationId == locationId, cancellationToken);
            
            if (inventory == null)
            {
                return false;
            }

            inventory.Stock += quantityChange;

            _db.SkuInventories.Update(inventory);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

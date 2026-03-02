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
    public class ShopRepository : IShopRepository
    {
        private readonly AppDbContext _db;
        public ShopRepository(AppDbContext db)
        {
            _db = db;
        }
        public async  Task<Shop?> GetShopByIdAsync(long id,int status, bool isDeleted, CancellationToken cancellationToken = default)
        {
            return await _db.Shops
                .Where(s => s.Id == id && s.Status == status && s.IsDeleted == isDeleted)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Shop?> CheckShopExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Shops
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Shop?> ShopNameExistsAsync(string shopName, CancellationToken cancellationToken = default)
        {
            return await _db.Shops
                .Where(s => s.ShopName == shopName)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Shop>> GetAllShopsAsync(
            int status,
            bool isDeleted,
            SortByRequest sortBy,
            int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Shops.AsQueryable();
            query = query.Where(sh => sh.Status == status && sh.IsDeleted == isDeleted);
            if (sortBy != null)
            {
                IOrderedQueryable<Shop>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sh => sh.Id) : query.OrderByDescending(sh => sh.Id))
                            : (ascending ? ordered.ThenBy(sh => sh.Id) : ordered.ThenByDescending(sh => sh.Id));
                        break;
                    case "ShopName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sh => sh.ShopName) : query.OrderByDescending(sh => sh.ShopName))
                            : (ascending ? ordered.ThenBy(sh => sh.ShopName) : ordered.ThenByDescending(sh => sh.ShopName));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sh => sh.CreatedAt) : query.OrderByDescending(sh => sh.CreatedAt))
                            : (ascending ? ordered.ThenBy(sh => sh.CreatedAt) : ordered.ThenByDescending(sh => sh.CreatedAt));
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
                query = query.OrderBy(sh => sh.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            var shops = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            return new PaginationResponse<Shop>
            {
                Items = shops,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Shop> AddShopAsync(Shop shop, CancellationToken cancellationToken = default)
        {
            _db.Shops.Add(shop);
            await _db.SaveChangesAsync(cancellationToken);
            return shop;
        }
        public async Task<List<Shop>> AddShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default)
        {
            _db.Shops.AddRange(shops);
            await _db.SaveChangesAsync(cancellationToken);
            return shops;
        }
        public async Task<Shop> UpdateShopAsync(Shop shop, CancellationToken cancellationToken = default)
        {
            _db.Shops.Update(shop);
            await _db.SaveChangesAsync(cancellationToken);
            return shop;
        }
        public async Task<List<Shop>> UpdateShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default)
        {
            _db.Shops.UpdateRange(shops);
            await _db.SaveChangesAsync(cancellationToken);
            return shops;
        }
        public async Task<bool> SoftDeleteShopAsync(long id, CancellationToken cancellationToken = default)
        {
            var shop = await _db.Shops.FindAsync(new object[] { id }, cancellationToken);
            if (shop == null)
            {
                return false;
            }
            if (shop.IsDeleted)
            {
                return true;
            }
            shop.IsDeleted = true;
            _db.Shops.Update(shop);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> DeleteShopAsync(long id, CancellationToken cancellationToken = default)
        {
            var shop = await _db.Shops.FindAsync(new object[] { id }, cancellationToken);
            if (shop == null)
            {
                return false;
            }
            if (shop.IsDeleted == false)
            {
                return false;
            }
            _db.Shops.Remove(shop);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}


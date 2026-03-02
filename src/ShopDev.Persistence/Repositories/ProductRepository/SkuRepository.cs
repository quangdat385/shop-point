namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Models;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using ShopDev.Persistence;

    public class SkuRepository : ISkuRepository
    {
        private readonly AppDbContext _db;

        public SkuRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Sku?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .Include(s => s.SkuSpecs)
                .Include(s => s.SkuAttr)
                .Include(s => s.SkuMedias)
                .Include(s => s.SkuInventories)
                .Include(s => s.ProductSkus)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<Sku?> GetBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .Include(s => s.SkuSpecs)
                .Include(s => s.SkuAttr)
                .Include(s => s.SkuMedias)
                .Include(s => s.SkuInventories)
                .Include(s => s.ProductSkus)
                .FirstOrDefaultAsync(s => s.SkuNo == skuNo, cancellationToken);
        }

        public async Task<Sku?> CheckSkuExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }
        public async Task<Sku?> CheckSkuExistBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .FirstOrDefaultAsync(s => s.SkuNo == skuNo, cancellationToken);
        }
        public async Task<Sku?> CheckSkuNoExistAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .FirstOrDefaultAsync(s => s.SkuNo == skuNo, cancellationToken);
        }

        public async Task<PaginationResponse<Sku>> GetAllSkusAsync(byte? status, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Skus
                .Include(s => s.SkuSpecs)
                .Include(s => s.SkuAttr)
                .Include(s => s.SkuMedias)
                .Include(s => s.SkuInventories)
                .Include(s => s.ProductSkus)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }
            if (sortBy != null)
            {
                IOrderedQueryable<Sku>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(m => m.Id) : query.OrderByDescending(m => m.Id))
                           : (ascending ? ordered.ThenBy(m => m.Id) : ordered.ThenByDescending(m => m.Id));
                        break;

                    case "SkuNo":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(m => m.SkuNo) : query.OrderByDescending(m => m.SkuNo))
                           : (ascending ? ordered.ThenBy(m => m.SkuNo) : ordered.ThenByDescending(m => m.SkuNo));
                        break;
                    case "SkuName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.SkuName) : query.OrderByDescending(m => m.SkuName))
                            : (ascending ? ordered.ThenBy(m => m.SkuName) : ordered.ThenByDescending(m => m.SkuName));
                        break;
                    case "SkuPrice":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.SkuPrice) : query.OrderByDescending(m => m.SkuPrice))
                            : (ascending ? ordered.ThenBy(m => m.SkuPrice) : ordered.ThenByDescending(m => m.SkuPrice));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.CreatedAt) : query.OrderByDescending(m => m.CreatedAt))
                            : (ascending ? ordered.ThenBy(m => m.CreatedAt) : ordered.ThenByDescending(m => m.CreatedAt));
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
                query = query.OrderByDescending(s => s.CreatedAt);
            }
            var totalRecords = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            return new PaginationResponse<Sku>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalRecords,
                TotalPages = (int)System.Math.Ceiling((double)totalRecords / limit),
                Items = items

            };
        }

        public async Task<Sku> AddSkuAsync(Sku sku, CancellationToken cancellationToken = default)
        {
            var existingSku = await _db.Skus.FirstOrDefaultAsync(s => s.SkuNo == sku.SkuNo, cancellationToken);
            if (existingSku != null)
                throw new Exception($"SKU with SkuNo '{sku.SkuNo}' already exists.");
            _db.Skus.Add(sku);
            await _db.SaveChangesAsync(cancellationToken);

            return sku;
        }
        public async Task<List<Sku>> AddSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default)
        {
            _db.Skus.AddRange(skus);
            await _db.SaveChangesAsync(cancellationToken);
            return skus;
        }

        public async Task<Sku> UpdateSkuAsync(Sku sku, CancellationToken cancellationToken = default)
        {
            _db.Skus.Update(sku);
            await _db.SaveChangesAsync(cancellationToken);

            return sku;
        }
        public async Task<List<Sku>> UpdateSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default)
        {
            _db.Skus.UpdateRange(skus);
            await _db.SaveChangesAsync(cancellationToken);
            return skus;
        }

        public async Task<bool> DeleteSkuAsync(long id, CancellationToken cancellationToken = default)
        {
            var sku = await _db.Skus.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
            if (sku == null)
            {
                return false;
            }

            _db.Skus.Remove(sku);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<List<Sku>> SearchBySkuNameAsync(string skuName, int page = 1, int limit = 10, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .Where(s => s.SkuName.Contains(skuName))
                .Include(s => s.SkuSpecs)
                .Include(s => s.SkuAttr)
                .Include(s => s.SkuMedias)
                .Include(s => s.SkuInventories)
                .Include(s => s.ProductSkus)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Sku>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.Skus
                .Where(s => s.ProductSkus.Any(ps => ps.ProductId == productId))
                .Include(s => s.SkuSpecs)
                .Include(s => s.SkuAttr)
                .Include(s => s.SkuMedias)
                .Include(s => s.SkuInventories)
                .Include(s => s.ProductSkus)
                .ToListAsync(cancellationToken);
        }
    }
}

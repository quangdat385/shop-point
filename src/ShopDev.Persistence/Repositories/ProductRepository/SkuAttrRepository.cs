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

    public class SkuAttrRepository : ISkuAttrRepository
    {
        private readonly AppDbContext _db;

        public SkuAttrRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<SkuAttr?> GetAttrByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.SkuAttrs
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<SkuAttr?> GetAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuAttrs
                .FirstOrDefaultAsync(a => a.SkuNo == skuNo, cancellationToken);
        }

        public async Task<PaginationResponse<SkuAttr>> GetAllAttrsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuAttrs.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuAttr>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(a => a.Id) : query.OrderByDescending(a => a.Id))
                            : (ascending ? ordered.ThenBy(a => a.Id) : ordered.ThenByDescending(a => a.Id));
                        break;
                    case "SkuNo":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(a => a.SkuNo) : query.OrderByDescending(a => a.SkuNo))
                            : (ascending ? ordered.ThenBy(a => a.SkuNo) : ordered.ThenByDescending(a => a.SkuNo));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(a => a.CreatedAt) : query.OrderByDescending(a => a.CreatedAt))
                            : (ascending ? ordered.ThenBy(a => a.CreatedAt) : ordered.ThenByDescending(a => a.CreatedAt));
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
                query = query.OrderBy(a => a.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SkuAttr>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<SkuAttr> AddAttrAsync(SkuAttr skuAttr, CancellationToken cancellationToken = default)
        {
            skuAttr.CreatedAt = DateTime.UtcNow;
            skuAttr.UpdatedAt = DateTime.UtcNow;

            _db.SkuAttrs.Add(skuAttr);
            await _db.SaveChangesAsync(cancellationToken);

            return skuAttr;
        }

        public async Task<SkuAttr> UpdateAttrAsync(SkuAttr skuAttr, CancellationToken cancellationToken = default)
        {
            skuAttr.UpdatedAt = DateTime.UtcNow;

            _db.SkuAttrs.Update(skuAttr);
            await _db.SaveChangesAsync(cancellationToken);

            return skuAttr;
        }

        public async Task<bool> DeleteAttrAsync(long id, CancellationToken cancellationToken = default)
        {
            var skuAttr = await _db.SkuAttrs.FindAsync(new object[] { id }, cancellationToken);
            if (skuAttr == null)
            {
                return false;
            }

            _db.SkuAttrs.Remove(skuAttr);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var skuAttr = await _db.SkuAttrs
                .FirstOrDefaultAsync(a => a.SkuNo == skuNo, cancellationToken);
            
            if (skuAttr == null)
            {
                return false;
            }

            _db.SkuAttrs.Remove(skuAttr);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> ExistsAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuAttrs
                .AnyAsync(a => a.SkuNo == skuNo, cancellationToken);
        }
    }
}

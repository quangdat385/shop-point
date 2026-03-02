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

    public class SkuSpecRepository : ISkuSpecRepository
    {
        private readonly AppDbContext _db;

        public SkuSpecRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<SkuSpec?> GetSpecByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.SkuSpecs
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public async Task<List<SkuSpec>> GetSpecsBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuSpecs
                .Where(s => s.SkuNo == skuNo)
                .OrderBy(s => s.Sort)
                .ThenBy(s => s.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<SkuSpec?> GetSpecBySkuNoAndNameAsync(string skuNo, string specName, CancellationToken cancellationToken = default)
        {
            return await _db.SkuSpecs
                .FirstOrDefaultAsync(s => s.SkuNo == skuNo && s.SpecName == specName, cancellationToken);
        }

        public async Task<PaginationResponse<SkuSpec>> GetAllSpecsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuSpecs.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuSpec>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.Id) : query.OrderByDescending(s => s.Id))
                            : (ascending ? ordered.ThenBy(s => s.Id) : ordered.ThenByDescending(s => s.Id));
                        break;
                    case "SkuNo":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.SkuNo) : query.OrderByDescending(s => s.SkuNo))
                            : (ascending ? ordered.ThenBy(s => s.SkuNo) : ordered.ThenByDescending(s => s.SkuNo));
                        break;
                    case "SpecName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.SpecName) : query.OrderByDescending(s => s.SpecName))
                            : (ascending ? ordered.ThenBy(s => s.SpecName) : ordered.ThenByDescending(s => s.SpecName));
                        break;
                    case "Sort":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.Sort) : query.OrderByDescending(s => s.Sort))
                            : (ascending ? ordered.ThenBy(s => s.Sort) : ordered.ThenByDescending(s => s.Sort));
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
                query = query.OrderBy(s => s.Sort).ThenBy(s => s.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SkuSpec>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<SkuSpec>> GetSpecsBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuSpecs.Where(s => s.SkuNo == skuNo).AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuSpec>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Sort":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.Sort) : query.OrderByDescending(s => s.Sort))
                            : (ascending ? ordered.ThenBy(s => s.Sort) : ordered.ThenByDescending(s => s.Sort));
                        break;
                    case "SpecName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(s => s.SpecName) : query.OrderByDescending(s => s.SpecName))
                            : (ascending ? ordered.ThenBy(s => s.SpecName) : ordered.ThenByDescending(s => s.SpecName));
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
                query = query.OrderBy(s => s.Sort).ThenBy(s => s.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SkuSpec>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<SkuSpec> AddSpecAsync(SkuSpec skuSpec, CancellationToken cancellationToken = default)
        {
            _db.SkuSpecs.Add(skuSpec);
            await _db.SaveChangesAsync(cancellationToken);

            return skuSpec;
        }
        public async Task<List<SkuSpec>> AddManySpecsAsync(List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default)
        {
            _db.SkuSpecs.AddRange(skuSpecs);
            await _db.SaveChangesAsync(cancellationToken);
            return skuSpecs;
        }

        public async Task<SkuSpec> UpdateSpecAsync(SkuSpec skuSpec, CancellationToken cancellationToken = default)
        {
            _db.SkuSpecs.Update(skuSpec);
            await _db.SaveChangesAsync(cancellationToken);

            return skuSpec;
        }
        public async Task<List<SkuSpec>> UpdateManySpecAsync(List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default)
        {
            _db.SkuSpecs.UpdateRange(skuSpecs);
            await _db.SaveChangesAsync(cancellationToken);
            return skuSpecs;
        }

        public async Task<bool> DeleteSpecAsync(long id, CancellationToken cancellationToken = default)
        {
            var skuSpec = await _db.SkuSpecs.FindAsync(new object[] { id }, cancellationToken);
            if (skuSpec == null)
            {
                return false;
            }

            _db.SkuSpecs.Remove(skuSpec);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteSpecsBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var specs = await _db.SkuSpecs
                .Where(s => s.SkuNo == skuNo)
                .ToListAsync(cancellationToken);
            
            if (specs.Count == 0)
            {
                return false;
            }

            _db.SkuSpecs.RemoveRange(specs);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetSpecCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuSpecs
                .Where(s => s.SkuNo == skuNo)
                .CountAsync(cancellationToken);
        }

        public async Task<List<SkuSpec>> SearchSpecByNameAsync(string specName, int page = 1, int limit = 10, CancellationToken cancellationToken = default)
        {
            return await _db.SkuSpecs
                .Where(s => s.SpecName.Contains(specName))
                .OrderBy(s => s.Sort)
                .ThenBy(s => s.SpecName)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }
    }
}

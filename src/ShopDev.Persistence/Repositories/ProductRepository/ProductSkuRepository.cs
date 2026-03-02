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

    public class ProductSkuRepository : IProductSkuRepository
    {
        private readonly AppDbContext _db;

        public ProductSkuRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductSku?> GetProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSkus
                .Where(ps => ps.ProductId == productId && ps.SkuId == skuId)
                .Include(ps => ps.SdProduct)
                .Include(ps => ps.Sku)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<ProductSku>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSkus
                .Where(ps => ps.ProductId == productId)
                .Include(ps => ps.SdProduct)
                .Include(ps => ps.Sku)
                .OrderBy(ps => ps.ProductId)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductSku>> GetProductsBySkuIdAsync(long skuId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSkus
                .Where(ps => ps.SkuId == skuId)
                .Include(ps => ps.SdProduct)
                .Include(ps => ps.Sku)
                .OrderBy(ps => ps.ProductId)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<ProductSku>> GetAllProductSkusAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductSkus.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductSku>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.ProductId) : query.OrderByDescending(ps => ps.ProductId))
                            : (ascending ? ordered.ThenBy(ps => ps.ProductId) : ordered.ThenByDescending(ps => ps.ProductId));
                        break;
                    case "SkuId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.SkuId) : query.OrderByDescending(ps => ps.SkuId))
                            : (ascending ? ordered.ThenBy(ps => ps.SkuId) : ordered.ThenByDescending(ps => ps.SkuId));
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
                query = query.OrderBy(ps => ps.ProductId);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(ps => ps.SdProduct)
                .Include(ps => ps.Sku)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductSku>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<ProductSku>> GetSkusByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductSkus.Where(ps => ps.ProductId == productId).AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductSku>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "SkuId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.SkuId) : query.OrderByDescending(ps => ps.SkuId))
                            : (ascending ? ordered.ThenBy(ps => ps.SkuId) : ordered.ThenByDescending(ps => ps.SkuId));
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
                query = query.OrderBy(ps => ps.SkuId);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(ps => ps.SdProduct)
                .Include(ps => ps.Sku)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductSku>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<ProductSku> AddProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default)
        {
            _db.ProductSkus.Add(productSku);
            await _db.SaveChangesAsync(cancellationToken);

            return productSku;
        }
        public async Task<List<ProductSku>> AddProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default)
        {
            _db.ProductSkus.AddRange(productSkus);
            await _db.SaveChangesAsync(cancellationToken);
            return productSkus;
        }
        public async Task<List<ProductSku>> UpdateProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default)
        {
            _db.ProductSkus.UpdateRange(productSkus);
            await _db.SaveChangesAsync(cancellationToken);
            return productSkus;
        }

        public async Task<ProductSku> UpdateProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default)
        {
            _db.ProductSkus.Update(productSku);
            await _db.SaveChangesAsync(cancellationToken);

            return productSku;
        }

        public async Task<bool> DeleteProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default)
        {
            var productSku = await _db.ProductSkus
                .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.SkuId == skuId, cancellationToken);
            
            if (productSku == null)
            {
                return false;
            }

            _db.ProductSkus.Remove(productSku);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productSkus = await _db.ProductSkus
                .Where(ps => ps.ProductId == productId)
                .ToListAsync(cancellationToken);
            
            if (productSkus.Count == 0)
            {
                return false;
            }

            _db.ProductSkus.RemoveRange(productSkus);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductSkusBySkuIdAsync(long skuId, CancellationToken cancellationToken = default)
        {
            var productSkus = await _db.ProductSkus
                .Where(ps => ps.SkuId == skuId)
                .ToListAsync(cancellationToken);
            
            if (productSkus.Count == 0)
            {
                return false;
            }

            _db.ProductSkus.RemoveRange(productSkus);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetSkuCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSkus
                .Where(ps => ps.ProductId == productId)
                .CountAsync(cancellationToken);
        }
    }
}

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
    public class ProductSoldRepository : IProductSoldRepository
    {
        private readonly AppDbContext _db;

        public ProductSoldRepository(AppDbContext db)
        {
            _db = db;
        }
        // Implement repository methods here
        public async Task<ProductSold?> GetProductSoldByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSolds
                .FirstOrDefaultAsync(ps => ps.Id == id, cancellationToken);

        }
        public async Task<ProductSold?> GetProductSoldByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductSolds
                .FirstOrDefaultAsync(ps => ps.ProductId == productId, cancellationToken);
        }
        public async Task<PaginationResponse<ProductSold>> GetAllProductSoldsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductSolds.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<ProductSold>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.Id) : query.OrderByDescending(ps => ps.Id))
                            : (ascending ? ordered.ThenBy(ps => ps.Id) : ordered.ThenByDescending(ps => ps.Id));
                        break;
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.ProductId) : query.OrderByDescending(ps => ps.ProductId))
                            : (ascending ? ordered.ThenBy(ps => ps.ProductId) : ordered.ThenByDescending(ps => ps.ProductId));
                        break;
                    case "Sold":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.Sold) : query.OrderByDescending(ps => ps.Sold))
                            : (ascending ? ordered.ThenBy(ps => ps.Sold) : ordered.ThenByDescending(ps => ps.Sold));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ps => ps.CreatedAt) : query.OrderByDescending(ps => ps.CreatedAt))
                            : (ascending ? ordered.ThenBy(ps => ps.CreatedAt) : ordered.ThenByDescending(ps => ps.CreatedAt));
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
                query = query.OrderBy(ps => ps.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<ProductSold>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
        public async Task<ProductSold> CreateProductSoldAsync(ProductSold productSold, CancellationToken cancellationToken = default)
        {
            _db.ProductSolds.Add(productSold);
            await _db.SaveChangesAsync(cancellationToken);
            return productSold;
        }
        public async Task<List<ProductSold>> CreateMultipleProductSoldsAsync(List<ProductSold> productSolds, CancellationToken cancellationToken = default)
        {
            _db.ProductSolds.AddRange(productSolds);
            await _db.SaveChangesAsync(cancellationToken);
            return productSolds;
        }
        public async Task<List<ProductSold>> UpdateMultipleProductSoldAsync(List<ProductSold> productSolds, CancellationToken cancellationToken = default)
        {
            _db.ProductSolds.UpdateRange(productSolds);
            await _db.SaveChangesAsync(cancellationToken);
            return productSolds;
        }
        public async Task<ProductSold> UpdateProductSoldAsync(ProductSold productSold, CancellationToken cancellationToken = default)
        {
            _db.ProductSolds.Update(productSold);
            await _db.SaveChangesAsync(cancellationToken);
            return productSold;
        }
        public async Task<bool> DeleteProductSoldAsync(long id, CancellationToken cancellationToken = default)
        {
            var productSold = await _db.ProductSolds.FindAsync(new object[] { id }, cancellationToken);
            if (productSold != null)
            {
                _db.ProductSolds.Remove(productSold);
                await _db.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
    }
}

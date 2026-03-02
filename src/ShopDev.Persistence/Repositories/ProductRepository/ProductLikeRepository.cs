namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    public class ProductLikeRepository : IProductLikeRepository
    {
        private readonly AppDbContext _db;
        public ProductLikeRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ProductLike?> GetProductLikeByProductIdAndUserIdAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductLikes
                .FirstOrDefaultAsync(pl => pl.ProductId == productId && pl.UserId == userId, cancellationToken);
        }
        public async Task<PaginationResponse<ProductLike>> GetProductLikesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductLikes.AsQueryable();
            query = query.Where(pl => pl.ProductId == productId);
            // Apply sorting
            if (sortBy != null && !string.IsNullOrEmpty(sortBy.Field))
            {
                IOrderedQueryable<ProductLike>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.UserId) : query.OrderByDescending(x => x.UserId))
                            : (ascending ? ordered.ThenBy(x => x.UserId) : ordered.ThenByDescending(x => x.UserId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt))
                            : (ascending ? ordered.ThenBy(x => x.CreatedAt) : ordered.ThenByDescending(x => x.CreatedAt));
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
                // Default sorting by CreatedAt descending
                query = query.OrderByDescending(x => x.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<ProductLike>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = limit,
                TotalPages = totalPages
            };
        }
        public async Task<PaginationResponse<ProductLike>> GetProductLikesByUserIdAsync(
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductLikes.AsQueryable();
            query = query.Where(pl => pl.UserId == userId);
            // Apply sorting
            if (sortBy != null && !string.IsNullOrEmpty(sortBy.Field))
            {
                IOrderedQueryable<ProductLike>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.ProductId) : query.OrderByDescending(x => x.ProductId))
                            : (ascending ? ordered.ThenBy(x => x.ProductId) : ordered.ThenByDescending(x => x.ProductId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt))
                            : (ascending ? ordered.ThenBy(x => x.CreatedAt) : ordered.ThenByDescending(x => x.CreatedAt));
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
                // Default sorting by CreatedAt descending
                query = query.OrderByDescending(x => x.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<ProductLike>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = limit,
                TotalPages = totalPages
            };
        }
        public async Task<PaginationResponse<ProductLike>> GetAllProductLikesAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductLikes.AsQueryable();
            // Apply sorting
            if (sortBy != null && !string.IsNullOrEmpty(sortBy.Field))
            {
                IOrderedQueryable<ProductLike>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.ProductId) : query.OrderByDescending(x => x.ProductId))
                            : (ascending ? ordered.ThenBy(x => x.ProductId) : ordered.ThenByDescending(x => x.ProductId));
                        break;
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.UserId) : query.OrderByDescending(x => x.UserId))
                            : (ascending ? ordered.ThenBy(x => x.UserId) : ordered.ThenByDescending(x => x.UserId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt))
                            : (ascending ? ordered.ThenBy(x => x.CreatedAt) : ordered.ThenByDescending(x => x.CreatedAt));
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
                // Default sorting by ProductId descending
                query = query.OrderByDescending(x => x.ProductId);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling(totalItems / (double)limit);
            return new PaginationResponse<ProductLike>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = limit,
                TotalPages = totalPages
            };
        }
        public async Task<ProductLike> AddProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default)
        {
            _db.ProductLikes.Add(productLike);
            await _db.SaveChangesAsync(cancellationToken);
            return productLike;
        }
        public async Task<List<ProductLike>> AddProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default)
        {
            _db.ProductLikes.AddRange(productLikes);
            await _db.SaveChangesAsync(cancellationToken);
            return productLikes;
        }
        public async Task<List<ProductLike>> UpdateProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default)
        {
            _db.ProductLikes.UpdateRange(productLikes);
            await _db.SaveChangesAsync(cancellationToken);
            return productLikes;
        }
        public async Task<ProductLike> UpdateProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default)
        {
            _db.ProductLikes.Update(productLike);
            await _db.SaveChangesAsync(cancellationToken);
            return productLike;
        }
        public async Task<bool> DeleteProductLikeAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            var productLike = await _db.ProductLikes
                    .FirstOrDefaultAsync(pl => pl.ProductId == productId && pl.UserId == userId, cancellationToken);
            if (productLike == null)
            {
                return false;
            }
            _db.ProductLikes.Remove(productLike);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> DeleteProductLikesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productLikes = await _db.ProductLikes
                    .Where(pl => pl.ProductId == productId)
                    .ToListAsync(cancellationToken);
            if (productLikes.Count == 0)
            {
                return false;
            }
            _db.ProductLikes.RemoveRange(productLikes);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> DeleteProductLikesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            var productLikes = await _db.ProductLikes
                    .Where(pl => pl.UserId == userId)
                    .ToListAsync(cancellationToken);
            if (productLikes.Count == 0)
            {
                return false;
            }
            _db.ProductLikes.RemoveRange(productLikes);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

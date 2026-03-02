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
    using Amazon.SimpleEmail.Model;
    public class ProductRateRepository : IProductRateRepository
    {
        private readonly AppDbContext _db;

        public ProductRateRepository(AppDbContext db)
        {
            _db = db;
        }
        // Implementation of IProductRateRepository methods would go here
        public async Task<ProductRate?> GetProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductRates
                .FirstOrDefaultAsync(pr => pr.ProductId == productId && pr.UserId == userId, cancellationToken);
        }
        public async Task<PaginationResponse<ProductRate>> GetRatesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductRates.AsQueryable();
            query = query.Where(pr => pr.ProductId == productId);
            if (sortBy != null)
            {
                IOrderedQueryable<ProductRate>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.UserId) : query.OrderByDescending(pr => pr.UserId))
                            : (ascending ? ordered.ThenBy(pr => pr.UserId) : ordered.ThenByDescending(pr => pr.UserId));
                        break;
                    case "Rating":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(pr => pr.Rating) : query.OrderByDescending(pr => pr.Rating))
                            : (ascending ? ordered.ThenBy(pr => pr.Rating) : ordered.ThenByDescending(pr => pr.Rating));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.CreatedAt) : query.OrderByDescending(pr => pr.CreatedAt))
                            : (ascending ? ordered.ThenBy(pr => pr.CreatedAt) : ordered.ThenByDescending(pr => pr.CreatedAt));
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
                query = query.OrderBy(pr => pr.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<ProductRate>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };

        }
        public async Task<PaginationResponse<ProductRate>> GetRatesByUserIdAsync(
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductRates.AsQueryable();
            query = query.Where(pr => pr.UserId == userId);
            if (sortBy != null)
            {
                IOrderedQueryable<ProductRate>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.ProductId) : query.OrderByDescending(pr => pr.ProductId))
                            : (ascending ? ordered.ThenBy(pr => pr.ProductId) : ordered.ThenByDescending(pr => pr.ProductId));
                        break;
                    case "Rating":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(pr => pr.Rating) : query.OrderByDescending(pr => pr.Rating))
                            : (ascending ? ordered.ThenBy(pr => pr.Rating) : ordered.ThenByDescending(pr => pr.Rating));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.CreatedAt) : query.OrderByDescending(pr => pr.CreatedAt))
                            : (ascending ? ordered.ThenBy(pr => pr.CreatedAt) : ordered.ThenByDescending(pr => pr.CreatedAt));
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
                query = query.OrderBy(pr => pr.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<ProductRate>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };

        }
        public async Task<PaginationResponse<ProductRate>> GetAllProductRatesAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductRates.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<ProductRate>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.ProductId) : query.OrderByDescending(pr => pr.ProductId))
                            : (ascending ? ordered.ThenBy(pr => pr.ProductId) : ordered.ThenByDescending(pr => pr.ProductId));
                        break;
                    case "UserId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.UserId) : query.OrderByDescending(pr => pr.UserId))
                            : (ascending ? ordered.ThenBy(pr => pr.UserId) : ordered.ThenByDescending(pr => pr.UserId));
                        break;
                    case "Rating":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(pr => pr.Rating) : query.OrderByDescending(pr => pr.Rating))
                            : (ascending ? ordered.ThenBy(pr => pr.Rating) : ordered.ThenByDescending(pr => pr.Rating));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pr => pr.CreatedAt) : query.OrderByDescending(pr => pr.CreatedAt))
                            : (ascending ? ordered.ThenBy(pr => pr.CreatedAt) : ordered.ThenByDescending(pr => pr.CreatedAt));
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
                query = query.OrderBy(pr => pr.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<ProductRate>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
        public async Task<ProductRate> AddProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default)
        {
            _db.ProductRates.Add(productRate);
            await _db.SaveChangesAsync(cancellationToken);
            return productRate;
        }
        public async Task<ProductRate> UpdateProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default)
        {
            _db.ProductRates.Update(productRate);
            await _db.SaveChangesAsync(cancellationToken);
            return productRate;
        }
        public async Task<List<ProductRate>> AddProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default)
        {
            _db.ProductRates.AddRange(productRates);
            await _db.SaveChangesAsync(cancellationToken);
            return productRates;
        }
        public async Task<List<ProductRate>> UpdateProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default)
        {
            _db.ProductRates.UpdateRange(productRates);
            await _db.SaveChangesAsync(cancellationToken);
            return productRates;
        }
        public async Task<bool> DeleteProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            var productRate = await _db.ProductRates
                .FirstOrDefaultAsync(pr => pr.ProductId == productId && pr.UserId == userId, cancellationToken);
            if (productRate == null)
            {
                return false;
            }
            _db.ProductRates.Remove(productRate);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> DeleteProductRatesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productRates = await _db.ProductRates
                .Where(pr => pr.ProductId == productId)
                .ToListAsync(cancellationToken);
            if (productRates.Count == 0)
            {
                return false;
            }
            _db.ProductRates.RemoveRange(productRates);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<bool> DeleteProductRatesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            var productRates = await _db.ProductRates
                .Where(pr => pr.UserId == userId)
                .ToListAsync(cancellationToken);
            if (productRates.Count == 0)
            {
                return false;
            }
            _db.ProductRates.RemoveRange(productRates);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<int> GetRateCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductRates
                .CountAsync(pr => pr.ProductId == productId, cancellationToken);
        }
    }
}

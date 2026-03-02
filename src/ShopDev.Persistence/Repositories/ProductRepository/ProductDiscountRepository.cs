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

    public class ProductDiscountRepository : IProductDiscountRepository
    {
        private readonly AppDbContext _db;

        public ProductDiscountRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductDiscount?> GetProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductDiscounts
                .Where(pd => pd.ProductId == productId && pd.DiscountId == discountId)
                .Include(pd => pd.SdProduct)
                .Include(pd => pd.Discount)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<ProductDiscount>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductDiscounts
                .Where(pd => pd.ProductId == productId)
                .Include(pd => pd.SdProduct)
                .Include(pd => pd.Discount)
                .OrderBy(pd => pd.Discount!.StartsAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductDiscount>> GetProductsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductDiscounts
                .Where(pd => pd.DiscountId == discountId)
                .Include(pd => pd.SdProduct)
                .Include(pd => pd.Discount)
                .OrderBy(pd => pd.SdProduct!.ProductName)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<ProductDiscount>> GetAllProductDiscountsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductDiscounts.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductDiscount>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pd => pd.ProductId) : query.OrderByDescending(pd => pd.ProductId))
                            : (ascending ? ordered.ThenBy(pd => pd.ProductId) : ordered.ThenByDescending(pd => pd.ProductId));
                        break;
                    case "DiscountId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pd => pd.DiscountId) : query.OrderByDescending(pd => pd.DiscountId))
                            : (ascending ? ordered.ThenBy(pd => pd.DiscountId) : ordered.ThenByDescending(pd => pd.DiscountId));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(pd => pd.SdProduct)
                .Include(pd => pd.Discount)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductDiscount>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<ProductDiscount> AddProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default)
        {
            _db.ProductDiscounts.Add(productDiscount);
            await _db.SaveChangesAsync(cancellationToken);

            return productDiscount;
        }
        public async Task<List<ProductDiscount>> AddProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default)
        {
            _db.ProductDiscounts.AddRange(productDiscounts);
            await _db.SaveChangesAsync(cancellationToken);
            return productDiscounts;
        }

        public async Task<List<ProductDiscount>> UpdateProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default)
        {
            _db.ProductDiscounts.UpdateRange(productDiscounts);
            await _db.SaveChangesAsync(cancellationToken);
            return productDiscounts;
        }

        public async Task<ProductDiscount> UpdateProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default)
        {
            _db.ProductDiscounts.Update(productDiscount);
            await _db.SaveChangesAsync(cancellationToken);

            return productDiscount;
        }

        public async Task<bool> DeleteProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default)
        {
            var productDiscount = await _db.ProductDiscounts
                .FirstOrDefaultAsync(pd => pd.ProductId == productId && pd.DiscountId == discountId, cancellationToken);
            
            if (productDiscount == null)
            {
                return false;
            }

            _db.ProductDiscounts.Remove(productDiscount);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productDiscounts = await _db.ProductDiscounts
                .Where(pd => pd.ProductId == productId)
                .ToListAsync(cancellationToken);
            
            if (productDiscounts.Count == 0)
            {
                return false;
            }

            _db.ProductDiscounts.RemoveRange(productDiscounts);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductDiscountsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default)
        {
            var productDiscounts = await _db.ProductDiscounts
                .Where(pd => pd.DiscountId == discountId)
                .ToListAsync(cancellationToken);
            
            if (productDiscounts.Count == 0)
            {
                return false;
            }

            _db.ProductDiscounts.RemoveRange(productDiscounts);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetDiscountCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductDiscounts
                .Where(pd => pd.ProductId == productId)
                .CountAsync(cancellationToken);
        }

        public async Task<List<ProductDiscount>> GetActiveProductDiscountsAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductDiscounts
                .Where(pd => pd.ProductId == productId && 
                             pd.Discount != null &&
                             pd.Discount.IsActive &&
                             pd.Discount.StartsAt <= DateTime.UtcNow &&
                             pd.Discount.EndsAt >= DateTime.UtcNow)
                .Include(pd => pd.SdProduct)
                .Include(pd => pd.Discount)
                .OrderBy(pd => pd.Discount!.StartsAt)
                .ToListAsync(cancellationToken);
        }
    }
}

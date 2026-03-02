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

    public class DiscountRepository : IDiscountRepository
    {
        private readonly AppDbContext _db;

        public DiscountRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Discount?> GetDiscountByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Discounts
                .Where(d => d.Id == id)
                .Include(d => d.ProductDiscounts)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Discount?> GetDiscountByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _db.Discounts
                .Where(d => d.Code == code)
                .Include(d => d.ProductDiscounts)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Discount?> CheckDiscountExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Discounts
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }

        public async Task<PaginationResponse<Discount>> GetAllDiscountsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Discounts.AsQueryable();
            query = query.Where(d => d.IsActive == isActive);

            if (sortBy != null)
            {
                IOrderedQueryable<Discount>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.Id) : query.OrderByDescending(d => d.Id))
                            : (ascending ? ordered.ThenBy(d => d.Id) : ordered.ThenByDescending(d => d.Id));
                        break;
                    case "Code":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.Code) : query.OrderByDescending(d => d.Code))
                            : (ascending ? ordered.ThenBy(d => d.Code) : ordered.ThenByDescending(d => d.Code));
                        break;
                    case "Percentage":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.Percentage) : query.OrderByDescending(d => d.Percentage))
                            : (ascending ? ordered.ThenBy(d => d.Percentage) : ordered.ThenByDescending(d => d.Percentage));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.CreatedAt) : query.OrderByDescending(d => d.CreatedAt))
                            : (ascending ? ordered.ThenBy(d => d.CreatedAt) : ordered.ThenByDescending(d => d.CreatedAt));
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
                query = query.OrderBy(d => d.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(d => d.ProductDiscounts)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<Discount>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<Discount>> SearchDiscountAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Discounts.AsQueryable();
            query = query.Where(d => d.IsActive == isActive);

            foreach (var searchBy in searchBies)
            {
                switch (searchBy.Field)
                {
                    case "Code":
                        if (searchBy.Value == null) break;
                        query = query.Where(d => d.Code.Contains(searchBy.Value));
                        break;
                    case "Description":
                        if (searchBy.Value == null) break;
                        query = query.Where(d => d.Description != null && d.Description.Contains(searchBy.Value));
                        break;
                    default:
                        break;
                }
            }

            // Sorting logic
            if (sortBy != null)
            {
                IOrderedQueryable<Discount>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.Id) : query.OrderByDescending(d => d.Id))
                            : (ascending ? ordered.ThenBy(d => d.Id) : ordered.ThenByDescending(d => d.Id));
                        break;
                    case "Code":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.Code) : query.OrderByDescending(d => d.Code))
                            : (ascending ? ordered.ThenBy(d => d.Code) : ordered.ThenByDescending(d => d.Code));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(d => d.CreatedAt) : query.OrderByDescending(d => d.CreatedAt))
                            : (ascending ? ordered.ThenBy(d => d.CreatedAt) : ordered.ThenByDescending(d => d.CreatedAt));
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
                query = query.OrderBy(d => d.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Include(d => d.ProductDiscounts)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<Discount>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<Discount> AddDiscountAsync(Discount discount, CancellationToken cancellationToken = default)
        {
            _db.Discounts.Add(discount);
            await _db.SaveChangesAsync(cancellationToken);
            return discount;
        }
        public async Task<List<Discount>> AddRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default)
        {
            _db.Discounts.AddRange(discounts);
            await _db.SaveChangesAsync(cancellationToken);
            return discounts;
        }

        public async Task<List<Discount>> UpdateRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default)
        {
            _db.Discounts.UpdateRange(discounts);
            await _db.SaveChangesAsync(cancellationToken);
            return discounts;
        }

        public async Task<Discount> UpdateDiscountAsync(Discount discount, CancellationToken cancellationToken = default)
        {
            _db.Discounts.Update(discount);
            await _db.SaveChangesAsync(cancellationToken);

            return discount;
        }

        public async Task<bool> DeleteDiscountAsync(long id, CancellationToken cancellationToken = default)
        {
            var discount = await _db.Discounts.FindAsync(new object[] { id }, cancellationToken);
            if (discount == null)
            {
                return false;
            }

            _db.Discounts.Remove(discount);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<List<Discount>> GetActiveDiscountsAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Discounts
                .Where(d => d.IsActive && d.StartsAt <= DateTime.UtcNow && d.EndsAt >= DateTime.UtcNow)
                .Include(d => d.ProductDiscounts)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Discount>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.Discounts
                .Where(d => d.ProductDiscounts.Any(pd => pd.ProductId == productId))
                .Include(d => d.ProductDiscounts)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> UpdateUsageCountAsync(long discountId, CancellationToken cancellationToken = default)
        {
            var discount = await _db.Discounts.FirstOrDefaultAsync(d => d.Id == discountId, cancellationToken);
            if (discount == null)
            {
                return false;
            }

            // Check if usage limit is exceeded
            if (discount.UsageLimit > 0 && discount.UsedCount >= discount.UsageLimit)
            {
                return false;
            }

            discount.UsedCount++;

            _db.Discounts.Update(discount);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

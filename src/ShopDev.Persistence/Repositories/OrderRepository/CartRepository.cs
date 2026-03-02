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
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _db;
        public CartRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Cart> CreateCartAsync(Cart cart, CancellationToken cancellationToken = default)
        {
            await _db.Carts.AddAsync(cart, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return cart;
        }
        public async Task<bool> DeleteCartAsync(long cartId, CancellationToken cancellationToken = default)
        {
            var cart = await _db.Carts.FindAsync(new object[] { cartId }, cancellationToken);
            if (cart == null)
            {
                return false;
            }
            _db.Carts.Remove(cart);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<Cart?> GetCartByIdAsync(long cartId, CancellationToken cancellationToken = default)
        {
            return await _db.Carts
                .Where(c => c.Id == cartId)
                .Include(c => c.Items)
                .Include(c => c.UserBase)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Cart?> CheckCartExsitAsync(long cartId, bool isCheckedOut, CancellationToken cancellationToken = default)
        {
            return await _db.Carts
                .Where(c => c.Id == cartId && c.IsCheckedOut == isCheckedOut)
                .Include(c => c.Items)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Cart>> GetCartByUserIdAsync(
            long userId,
            bool isCheckedOut,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Carts.AsQueryable();
            query = query.Where(c => c.UserId == userId && c.IsCheckedOut == isCheckedOut)
                .Include(c => c.Items)
                .Include(c => c.UserBase);
            if (sortBy != null)
            {
                IOrderedQueryable<Cart>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "TotalAmount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.TotalAmount) : query.OrderByDescending(c => c.TotalAmount))
                            : (ascending ? ordered.ThenBy(c => c.TotalAmount) : ordered.ThenByDescending(c => c.TotalAmount));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
                        break;
                    default :
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            } else
            {
                query = query.OrderByDescending(c => c.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Cart>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<Cart>> GetAllCartsAsync(
            SortByRequest sortBy,
            bool isCheckedOut,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Carts.AsQueryable();
            query = query.Where(c => c.IsCheckedOut == isCheckedOut)
                .Include(c => c.Items)
                .Include(c => c.UserBase);
            if (sortBy != null)
            {
                IOrderedQueryable<Cart>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "TotalAmount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.TotalAmount) : query.OrderByDescending(c => c.TotalAmount))
                            : (ascending ? ordered.ThenBy(c => c.TotalAmount) : ordered.ThenByDescending(c => c.TotalAmount));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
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
                query = query.OrderByDescending(c => c.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Cart>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Cart> UpdateCartAsync(Cart cart, CancellationToken cancellationToken = default)
        {
            _db.Carts.Update(cart);
            await _db.SaveChangesAsync(cancellationToken);
            return cart;
        }
    }
}


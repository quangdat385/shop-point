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
    public class CartItemRepository : ICartItemRepository
    {
        private readonly AppDbContext _db;
        public CartItemRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<CartItem> AddCartItemAsync(CartItem cartItem, CancellationToken cancellationToken = default)
        {
            await _db.CartItems.AddAsync(cartItem, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return cartItem;
        }
        public async Task<bool> DeleteCartItemAsync(long cartItemId, CancellationToken cancellationToken = default)
        {
            var cartItem = await _db.CartItems.FindAsync(new object[] { cartItemId }, cancellationToken);
            if (cartItem == null)
            {
                return false;
            }
            _db.CartItems.Remove(cartItem);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<CartItem?> GetCartItemByIdAsync(long cartItemId, CancellationToken cancellationToken = default)
        {
            return await _db.CartItems
                .Where(ci => ci.Id == cartItemId)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<CartItem>> GetCartItemsByCartIdAsync(
            long cartId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.CartItems.AsQueryable();
            query = query.Where(ci => ci.CartId == cartId);
            if (sortBy != null)
            {
                IOrderedQueryable<CartItem>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "id":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ci => ci.Id) : query.OrderByDescending(ci => ci.Id))
                           : (ascending ? ordered.ThenBy(ci => ci.Id) : ordered.ThenByDescending(ci => ci.Id));
                        break;
                    case "productName":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ci => ci.ProductName) : query.OrderByDescending(ci => ci.ProductName))
                           : (ascending ? ordered.ThenBy(ci => ci.ProductName) : ordered.ThenByDescending(ci => ci.ProductName));
                        break;
                    case "quantity":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ci => ci.Quantity) : query.OrderByDescending(ci => ci.Quantity))
                           : (ascending ? ordered.ThenBy(ci => ci.Quantity) : ordered.ThenByDescending(ci => ci.Quantity));
                        break;
                    case "unitPrice":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ci => ci.UnitPrice) : query.OrderByDescending(ci => ci.UnitPrice))
                           : (ascending ? ordered.ThenBy(ci => ci.UnitPrice) : ordered.ThenByDescending(ci => ci.UnitPrice));
                        break;
                    case "createdAt":
                        ordered = ordered == null
                           ? (ascending ? query.OrderBy(ci => ci.CreatedAt) : query.OrderByDescending(ci => ci.CreatedAt))
                           : (ascending ? ordered.ThenBy(ci => ci.CreatedAt) : ordered.ThenByDescending(ci => ci.CreatedAt));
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
                query = query.OrderBy(ci => ci.Id);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            return new PaginationResponse<CartItem>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = limit,
                TotalPages = (int)System.Math.Ceiling((double)totalItems / limit)
            };
        }
        public async Task<CartItem> UpdateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken = default)
        {
            _db.CartItems.Update(cartItem);
            await _db.SaveChangesAsync(cancellationToken);
            return cartItem;
        }
    }
}

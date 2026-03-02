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
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;
        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            await _db.Orders.AddAsync(order, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return order;
        }
        public async Task<bool> DeleteOrderAsync(long orderId, CancellationToken cancellationToken = default)
        {
            var order = await _db.Orders.FindAsync(new object[] { orderId }, cancellationToken);
            if (order == null)
            {
                return false;
            }
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<Order?> GetOrderByIdAsync(long orderId, string status, CancellationToken cancellationToken = default)
        {
            return await _db.Orders
                .Where(o => o.Id == orderId && o.Status == status)
                .Include(o => o.Items)
                .Include(o => o.UserBase)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Order>> GetOrdersByUserIdAsync(
            long userId,
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Orders.AsQueryable();
            query = query.Where(p => p.UserId == userId && p.Status == status)
                .Include(o => o.Items)
                .Include(o => o.UserBase);

            if (sortBy != null)
            {
                IOrderedQueryable<Order>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.Id) : query.OrderByDescending(o => o.Id))
                            : (ascending ? ordered.ThenBy(o => o.Id) : ordered.ThenByDescending(o => o.Id));
                        break;
                    case "PlacedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.PlacedAt) : query.OrderByDescending(o => o.PlacedAt))
                            : (ascending ? ordered.ThenBy(o => o.PlacedAt) : ordered.ThenByDescending(o => o.PlacedAt));
                        break;
                    case "TotalAmount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.TotalAmount) : query.OrderByDescending(o => o.TotalAmount))
                            : (ascending ? ordered.ThenBy(o => o.TotalAmount) : ordered.ThenByDescending(o => o.TotalAmount));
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
                query = query.OrderByDescending(o => o.PlacedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Order>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<Order>> GetAllOrdersAsync(
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Orders.AsQueryable();
            query = query.Where(p => p.Status == status)
                .Include(o => o.Items)
                .Include(o => o.UserBase);
            if (sortBy != null)
            {
                IOrderedQueryable<Order>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.Id) : query.OrderByDescending(o => o.Id))
                            : (ascending ? ordered.ThenBy(o => o.Id) : ordered.ThenByDescending(o => o.Id));
                        break;
                    case "PlacedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.PlacedAt) : query.OrderByDescending(o => o.PlacedAt))
                            : (ascending ? ordered.ThenBy(o => o.PlacedAt) : ordered.ThenByDescending(o => o.PlacedAt));
                        break;
                    case "TotalAmount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(o => o.TotalAmount) : query.OrderByDescending(o => o.TotalAmount))
                            : (ascending ? ordered.ThenBy(o => o.TotalAmount) : ordered.ThenByDescending(o => o.TotalAmount));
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
                query = query.OrderByDescending(o => o.PlacedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Order>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Order> UpdateOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync(cancellationToken);
            return order;
        }
    }
}

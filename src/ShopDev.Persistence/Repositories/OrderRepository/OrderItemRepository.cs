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
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _db;
        public OrderItemRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<OrderItem> CreateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken = default)
        {
            await _db.OrderItems.AddAsync(orderItem, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return orderItem;
        }
        public async Task<bool> DeleteOrderItemAsync(long orderItemId, CancellationToken cancellationToken = default)
        {
            var orderItem = await _db.OrderItems.FindAsync(new object[] { orderItemId }, cancellationToken);
            if (orderItem == null)
            {
                return false;
            }
            _db.OrderItems.Remove(orderItem);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<OrderItem?> GetOrderItemByIdAsync(long orderItemId, CancellationToken cancellationToken = default)
        {
            return await _db.OrderItems
                .FirstOrDefaultAsync(oi => oi.Id == orderItemId, cancellationToken);
        }
        public async Task<PaginationResponse<OrderItem>> GetOrderItemsByOrderIdAsync(
            long orderId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.OrderItems.AsQueryable();
            query = query.Where(oi => oi.OrderId == orderId);
            if (sortBy != null)
            {
                IOrderedQueryable<OrderItem>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(oi => oi.Id) : query.OrderByDescending(oi => oi.Id))
                            : (ascending ? ordered.ThenBy(oi => oi.Id) : ordered.ThenByDescending(oi => oi.Id));
                        break;
                    case "ProductName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(oi => oi.ProductName) : query.OrderByDescending(oi => oi.ProductName))
                            : (ascending ? ordered.ThenBy(oi => oi.ProductName) : ordered.ThenByDescending(oi => oi.ProductName));
                        break;
                    case "Quantity":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(oi => oi.Quantity) : query.OrderByDescending(oi => oi.Quantity))
                            : (ascending ? ordered.ThenBy(oi => oi.Quantity) : ordered.ThenByDescending(oi => oi.Quantity));
                        break;
                    case "UnitPrice":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(oi => oi.UnitPrice) : query.OrderByDescending(oi => oi.UnitPrice))
                            : (ascending ? ordered.ThenBy(oi => oi.UnitPrice) : ordered.ThenByDescending(oi => oi.UnitPrice));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(oi => oi.CreatedAt) : query.OrderByDescending(oi => oi.CreatedAt))
                            : (ascending ? ordered.ThenBy(oi => oi.CreatedAt) : ordered.ThenByDescending(oi => oi.CreatedAt));
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            } else
            {
                query = query.OrderBy(oi => oi.Id);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var orderItems = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            return new PaginationResponse<OrderItem>
            {
                Items = orderItems,
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = limit,
                TotalPages = (int)System.Math.Ceiling((double)totalItems / limit)
            };
        }
        public async Task<OrderItem> UpdateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken = default)
        {
            _db.OrderItems.Update(orderItem);
            await _db.SaveChangesAsync(cancellationToken);
            return orderItem;
        }
    }
}

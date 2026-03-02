namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IOrderItemRepository
    {
        Task<OrderItem> CreateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken = default);
        Task<OrderItem?> GetOrderItemByIdAsync(long orderItemId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<OrderItem>> GetOrderItemsByOrderIdAsync(
            long orderId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<OrderItem> UpdateOrderItemAsync(OrderItem orderItem, CancellationToken cancellationToken = default);
        Task<bool> DeleteOrderItemAsync(long orderItemId, CancellationToken cancellationToken = default);
    }
}

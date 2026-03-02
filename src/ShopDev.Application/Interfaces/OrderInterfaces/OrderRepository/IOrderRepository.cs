namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order, CancellationToken cancellationToken = default);
        Task<Order?> GetOrderByIdAsync(long orderId,string status, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Order>> GetOrdersByUserIdAsync(
            long userId,
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Order>> GetAllOrdersAsync(
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<Order> UpdateOrderAsync(Order order, CancellationToken cancellationToken = default);
        Task<bool> DeleteOrderAsync(long orderId, CancellationToken cancellationToken = default);
    }
}

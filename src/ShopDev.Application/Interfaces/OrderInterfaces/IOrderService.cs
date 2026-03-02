namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IOrderService
    {
        // cart methods
        //Task<CartResponse> CreateCartAsync(Cart cart, CancellationToken cancellationToken = default);
        //Task<CartResponse> GetCartByIdAsync(long cartId, CancellationToken cancellationToken = default);
        Task<CartResponse> CheckCartExsitAsync(long cartId, bool isCheckedOut, CancellationToken cancellationToken = default);
        //Task<PaginationResponse<CartResponse>> GetCartByUserIdAsync(
        //    long userId,
        //    bool isCheckedOut,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<CartResponse>> GetAllCartsAsync(
        //    SortByRequest sortBy,
        //    bool isCheckedOut,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<CartResponse> UpdateCartAsync(Cart cart, CancellationToken cancellationToken = default);
        //Task<bool> DeleteCartAsync(long cartId, CancellationToken cancellationToken = default);
        // order methods
        //Task<OrderResponse> CreateOrderAsync(Order order, CancellationToken cancellationToken = default);
        //Task<OrderResponse?> GetOrderByIdAsync(long orderId, string status, CancellationToken cancellationToken = default);
        //Task<PaginationResponse<OrderResponse>> GetOrdersByUserIdAsync(
        //    long userId,
        //    string status,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<OrderResponse>> GetAllOrdersAsync(
        //    string status,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<OrderResponse> UpdateOrderAsync(Order order, CancellationToken cancellationToken = default);
        //Task<bool> DeleteOrderAsync(long orderId, CancellationToken cancellationToken = default);
    }
}

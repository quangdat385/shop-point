namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface ICartRepository
    {
        Task<Cart> CreateCartAsync(Cart cart, CancellationToken cancellationToken = default);
        Task<Cart?> GetCartByIdAsync(long cartId, CancellationToken cancellationToken = default);
        Task<Cart?> CheckCartExsitAsync(long cartId, bool isCheckedOut, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Cart>> GetCartByUserIdAsync(
            long userId,
            bool isCheckedOut,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Cart>> GetAllCartsAsync(
            SortByRequest sortBy,
            bool isCheckedOut,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<Cart> UpdateCartAsync(Cart cart, CancellationToken cancellationToken = default);
        Task<bool> DeleteCartAsync(long cartId, CancellationToken cancellationToken = default);
    }
}

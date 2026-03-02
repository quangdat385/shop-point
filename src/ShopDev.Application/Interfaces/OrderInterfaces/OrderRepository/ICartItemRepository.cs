namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface ICartItemRepository
    {
        Task<CartItem> AddCartItemAsync(CartItem cartItem, CancellationToken cancellationToken = default);
        Task<CartItem?> GetCartItemByIdAsync(long cartItemId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<CartItem>> GetCartItemsByCartIdAsync(
            long cartId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<CartItem> UpdateCartItemAsync(CartItem cartItem, CancellationToken cancellationToken = default);
        Task<bool> DeleteCartItemAsync(long cartItemId, CancellationToken cancellationToken = default);
    }
}

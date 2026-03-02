namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IProductLikeRepository
    {
        Task<ProductLike?> GetProductLikeByProductIdAndUserIdAsync(long productId,long userId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLike>> GetProductLikesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLike>> GetProductLikesByUserIdAsync(
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLike>> GetAllProductLikesAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductLike> AddProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default);
        Task<List<ProductLike>> AddProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default);
        Task<List<ProductLike>> UpdateProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default);
        Task<ProductLike> UpdateProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikeAsync(long productId,long userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    }
}

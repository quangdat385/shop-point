namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IProductCommentRepository
    {
        Task<ProductComment?> GetProductCommentByIdAsync(long id,bool isDeleted, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductComment>> GetCommentsByProductIdAsync(
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductComment>> GetProductCommentsByParentIdAsync(
            long ParentCommentId,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductComment> AddProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default);
        Task<ProductComment> UpdateProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default);
    }
}

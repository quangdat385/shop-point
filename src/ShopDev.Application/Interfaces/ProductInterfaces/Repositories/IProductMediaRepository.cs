namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IProductMediaRepository
    {
        Task<ProductMedia?> GetMediaByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<ProductMedia>> GetMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductMedia>> GetImagesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductMedia>> GetVideosByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductMedia>> GetAllProductMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductMedia>> GetMediaByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductMedia> AddMediaAsync(ProductMedia media, CancellationToken cancellationToken = default);
        Task<List<ProductMedia>> AddMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default);
        Task<List<ProductMedia>> UpdateMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default);
        Task<ProductMedia> UpdateMediaAsync(ProductMedia media, CancellationToken cancellationToken = default);
        Task<bool> DeleteMediaAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetMediaCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetImageCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

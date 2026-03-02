namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISkuMediaRepository
    {
        Task<SkuMedia?> GetMediaByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<SkuMedia>> GetMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuMedia>> GetImagesBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuMedia>> GetVideosBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuMedia>> GetAllMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuMedia>> GetMediaBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuMedia> AddMediaAsync(SkuMedia media, CancellationToken cancellationToken = default);
        Task<List<SkuMedia>> AddMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default);
        Task<List<SkuMedia>> UpdateMediaRangeAsycn(List<SkuMedia> mediaList, CancellationToken cancellationToken = default);
        Task<SkuMedia> UpdateMediaAsync(SkuMedia media, CancellationToken cancellationToken = default);
        Task<bool> DeleteMediaAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetMediaCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetImageCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
    }
}

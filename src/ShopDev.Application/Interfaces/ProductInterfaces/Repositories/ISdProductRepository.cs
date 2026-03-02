namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISdProductRepository
    {
        Task<SdProduct?> GetProductByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<SdProduct?> CheckProductExistAsync(long id, CancellationToken cancellationToken = default);
        Task<SdProduct?> GetProductBySpuNoAsync(string spuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProduct>> GetAllProductAsync(
            byte productStatus,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProduct>> SearchProductAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProduct>> SearchProductWithParallelAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<SdProduct> AddProductAsync(SdProduct product, CancellationToken cancellationToken = default);
        Task<List<SdProduct>> AddRangeProductAsync(List<SdProduct> products, CancellationToken cancellationToken = default);
        Task<SdProduct> UpdateProductAsync(SdProduct product, CancellationToken cancellationToken = default);
        Task<List<SdProduct>> UpdateRangeProductAsync(List<SdProduct> products, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductAsync(long id, CancellationToken cancellationToken = default);
    }
}

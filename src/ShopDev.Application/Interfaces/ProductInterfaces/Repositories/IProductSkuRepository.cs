namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IProductSkuRepository
    {
        Task<ProductSku?> GetProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default);
        Task<List<ProductSku>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductSku>> GetProductsBySkuIdAsync(long skuId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductSku>> GetAllProductSkusAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductSku>> GetSkusByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductSku> AddProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default);
        Task<List<ProductSku>> AddProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default);
        Task<List<ProductSku>> UpdateProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default);
        Task<ProductSku> UpdateProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSkusBySkuIdAsync(long skuId, CancellationToken cancellationToken = default);
        Task<int> GetSkuCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

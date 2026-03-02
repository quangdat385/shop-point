namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IProductRateRepository
    {
        Task<ProductRate?> GetProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRate>> GetRatesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRate>> GetRatesByUserIdAsync(
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRate>> GetAllProductRatesAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductRate> AddProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default);
        Task<ProductRate> UpdateProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default);
        Task<List<ProductRate>> AddProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default);
        Task<List<ProductRate>> UpdateProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRatesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRatesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<int> GetRateCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

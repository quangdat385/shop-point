namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IProductLocationRepository
    {
        Task<ProductLocation?> GetProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default);
        Task<List<ProductLocation>> GetLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductLocation>> GetProductsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLocation>> GetAllProductLocationsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductLocation> AddProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default);
        Task<ProductLocation> UpdateProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default);
        Task<List<ProductLocation>> AddProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default);
        Task<List<ProductLocation>> UpdateProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLocationsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<int> GetLocationCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

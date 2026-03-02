namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IProductSoldRepository
    {
        Task<ProductSold?> GetProductSoldByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<ProductSold?> GetProductSoldByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductSold>> GetAllProductSoldsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductSold> CreateProductSoldAsync(ProductSold productSold, CancellationToken cancellationToken = default);
        Task<List<ProductSold>> CreateMultipleProductSoldsAsync(List<ProductSold> productSolds, CancellationToken cancellationToken = default);
        Task<List<ProductSold>> UpdateMultipleProductSoldAsync(List<ProductSold> productSolds, CancellationToken cancellationToken = default);
        Task<ProductSold> UpdateProductSoldAsync(ProductSold productSold, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSoldAsync(long id, CancellationToken cancellationToken = default); 
    }
}

namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IProductDiscountRepository
    {
        Task<ProductDiscount?> GetProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default);
        Task<List<ProductDiscount>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductDiscount>> GetProductsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductDiscount>> GetAllProductDiscountsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductDiscount> AddProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default);
        Task<List<ProductDiscount>> AddProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default);
        Task<List<ProductDiscount>> UpdateProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default);
        Task<ProductDiscount> UpdateProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default);
        Task<int> GetDiscountCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductDiscount>> GetActiveProductDiscountsAsync(long productId, CancellationToken cancellationToken = default);
    }
}

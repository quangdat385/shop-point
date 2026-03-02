namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IProductCategoryRepository
    {
        Task<ProductCategory?> GetProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default);
        Task<List<ProductCategory>> GetCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProduct>> GetProductsByCategoryIdAsync(
            long categoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            byte product_status = 1,
            bool is_deleted = false,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductCategory>> GetAllProductCategoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductCategory> AddProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default);
        Task<List<ProductCategory>> AddProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default);
        Task<List<ProductCategory>> UpdateProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default);
        Task<ProductCategory> UpdateProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCategoriesByCategoryIdAsync(long categoryId, CancellationToken cancellationToken = default);
        Task<int> GetCategoryCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

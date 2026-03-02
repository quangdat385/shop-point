namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IProductService
    {
        //category repository interface methods
        Task<CategoryResponse> GetCategoryByIdAsync(long id, bool isAdmin, bool isActive, CancellationToken cancellationToken = default);
        Task<PaginationResponse<CategoryResponse>> GetAllCategoriesAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<CategoryResponse> AddCategoryAsync(Category category, CancellationToken cancellationToken = default);
        Task<List<CategoryResponse>> AddBulkCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default);
        Task<CategoryResponse> UpdateCategoryAsync(Category category, long id, CancellationToken cancellationToken = default);
        Task<List<CategoryResponse>> UpdateBulkCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default);
        Task<CategoryResponse> UpdateIsActiveCategoryAsync(bool isActive, long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteCategoryAsync(long id, CancellationToken cancellationToken = default);

        // product repository interface methods
        Task<SdProductResponse> GetProductByIdAsync(long id,bool isAdmin, CancellationToken cancellationToken = default);
        Task<SdProductResponse> CheckProductExistAsync(long id, CancellationToken cancellationToken = default);
        Task<SdProductResponse> GetProductBySpuNoAsync(string spuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProductResponse>> GetAllProductAsync(byte productStatus, bool isDeleted, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProductResponse>> SearchProductAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SdProductResponse> AddProductAsync(SdProduct product, CancellationToken cancellationToken = default);
        Task<List<SdProductResponse>> AddBulkProductsAsync(List<SdProduct> products, CancellationToken cancellationToken = default);
        Task<SdProductResponse> UpdateProductAsync(SdProduct product, CancellationToken cancellationToken = default);
        Task<List<SdProductResponse>> UpdateBulkProductsAsync(List<SdProduct> products, CancellationToken cancellationToken = default);
        Task<SdProductResponse> UpdateProductStatusAsync(long id, byte status, CancellationToken cancellationToken = default);
        Task<SdProductResponse> UpdateProductShopAsync(long id, long shopId, CancellationToken cancellationToken = default);
        Task<SdProductResponse> SoftDeleteProductAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductAsync(long id, CancellationToken cancellationToken = default);
        Task<SdProductResponse> UpdateIsDeletedAsync(long id, bool isDeleted, CancellationToken cancellationToken = default);

        // SKU repository interface methods
        Task<SkuResponse> GetSkuByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<SkuResponse> GetSkuBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuResponse>> GetAllSkusAsync(byte status, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuResponse> AddSkuAsync(Sku sku, CancellationToken cancellationToken = default);
        Task<SkuResponse> UpdateSkuAsync(Sku sku, CancellationToken cancellationToken = default);
        Task<List<SkuResponse>> AddBulkSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default);
        Task<List<SkuResponse>> UpdateBulkSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default);
        Task<SkuResponse> UpdateSkuSpecAsync(long id, SkuSpec skuSpec, CancellationToken cancellationToken = default);
        Task<SkuResponse> UpdateManySkuSpecAsync(long id, List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default);
        Task<SkuResponse> UpdateSkuStatusAsync(long id, byte status, CancellationToken cancellationToken = default);
        Task<SkuResponse> UpdateSkuAtributesAsync(string skuNo, Dictionary<string, object> attributes, CancellationToken cancellationToken = default);
        Task<SkuResponse> AddSpecsToSkuAsync(string skuNo, List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuAsync(long id, CancellationToken cancellationToken = default);
        Task<List<SkuResponse>> SearchSkuByNameAsync(string skuName, int page, int limit, CancellationToken cancellationToken = default);
        Task<List<SkuResponse>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default);

        // Discount repository interface methods
        Task<DiscountResponse> GetDiscountByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<DiscountResponse> GetDiscountByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<PaginationResponse<DiscountResponse>> GetAllDiscountsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<DiscountResponse>> SearchDiscountAsync(
            bool isActive,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<DiscountResponse> AddDiscountAsync(Discount discount, CancellationToken cancellationToken = default);
        Task<List<DiscountResponse>> AddRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default);
        Task<DiscountResponse> UpdateDiscountAsync(Discount discount, CancellationToken cancellationToken = default);
        Task<List<DiscountResponse>> UpdateRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default);
        Task<bool> DeleteDiscountAsync(long id, CancellationToken cancellationToken = default);
        Task<List<DiscountResponse>> GetActiveDiscountsAsync(CancellationToken cancellationToken = default);
        Task<List<DiscountResponse>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> UpdateDiscountUsageCountAsync(long discountId, CancellationToken cancellationToken = default);

        // Location repository interface methods
        Task<LocationResponse> GetLocationByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<LocationResponse> GetLocationBySlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<PaginationResponse<LocationResponse>> GetAllLocationsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<LocationResponse>> SearchLocationAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<LocationResponse> AddLocationAsync(Location location, CancellationToken cancellationToken = default);
        Task<List<LocationResponse>> AddRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default);
        Task<List<LocationResponse>> UpdateRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default);
        Task<LocationResponse> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default);
        Task<LocationResponse> UpdateIsActiveLocationAsync(bool isActive, long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteLocationAsync(long id, CancellationToken cancellationToken = default);
        Task<List<LocationResponse>> GetLocationsByCountryAsync(string country, CancellationToken cancellationToken = default);
        Task<List<LocationResponse>> GetLocationsByCityAsync(string city, CancellationToken cancellationToken = default);

        // Product-Category repository interface methods
        Task<ProductCategoryResponse> GetProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default);
        Task<List<ProductCategoryResponse>> GetCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SdProductResponse>> GetProductsByCategoryIdAsync(long categoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            byte product_status = 1,
            bool is_deleted = false,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductCategoryResponse>> GetAllProductCategoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductCategoryResponse> AddProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default);
        Task<List<ProductCategoryResponse>> AddProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default);
        Task<List<ProductCategoryResponse>> UpdateProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default);
        Task<ProductCategoryResponse> UpdateProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetCategoryCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);

        // Product-Discount repository interface methods
        Task<ProductDiscountResponse> GetProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductDiscountResponse>> GetAllProductDiscountsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductDiscountResponse> AddProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default);
        Task<ProductDiscountResponse> UpdateProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductDiscountResponse>> AddProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default);
        Task<List<ProductDiscountResponse>> UpdateProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductDiscountsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default);
        Task<int> GetDiscountCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductDiscountResponse>> GetActiveProductDiscountsAsync(long productId, CancellationToken cancellationToken = default);

        // Product-Location repository interface methods
        Task<ProductLocationResponse> GetProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default);
        Task<List<ProductLocationResponse>> GetLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductLocationResponse>> GetProductsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLocationResponse>> GetAllProductLocationsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductLocationResponse> AddProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default);
        Task<List<ProductLocationResponse>> AddProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default);
        Task<List<ProductLocationResponse>> UpdateProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default);
        Task<ProductLocationResponse> UpdateProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetLocationCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);

        // Product-Media repository interface methods
        Task<ProductMediaResponse> GetProductMediaByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<ProductMediaResponse>> GetMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductMediaResponse>> GetImagesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<List<ProductMediaResponse>> GetVideosByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductMediaResponse>> GetAllProductMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductMediaResponse>> GetMediaByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductMediaResponse> AddProductMediaAsync(ProductMedia media, CancellationToken cancellationToken = default);
        Task<ProductMediaResponse> UpdateProductMediaAsync(ProductMedia media, CancellationToken cancellationToken = default);
        Task<List<ProductMediaResponse>> AddProductMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default);
        Task<List<ProductMediaResponse>> UpdateProductMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductMediaAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetMediaCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);

        // Product-SKU repository interface methods
        Task<ProductSkuResponse> GetProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default);
        Task<List<ProductSkuResponse>> GetProductsBySkuIdAsync(long skuId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductSkuResponse>> GetAllProductSkusAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductSkuResponse>> GetSkusByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ProductSkuResponse> AddProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default);
        Task<List<ProductSkuResponse>> AddProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default);
        Task<List<ProductSkuResponse>> UpdateProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default);
        Task<ProductSkuResponse> UpdateProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<int> GetSkuCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);

        // SKU-Media repository interface methods
        Task<SkuMediaResponse> GetSkuMediaByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<SkuMediaResponse>> GetSkuMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuMediaResponse>> GetSkuImagesBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuMediaResponse>> GetSkuVideosBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuMediaResponse>> GetAllSkuMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuMediaResponse>> GetSkuMediaBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuMediaResponse> AddSkuMediaAsync(SkuMedia media, CancellationToken cancellationToken = default);
        Task<List<SkuMediaResponse>> AddSkuMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default);
        Task<List<SkuMediaResponse>> UpdateSkuMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default);
        Task<SkuMediaResponse> UpdateSkuMediaAsync(SkuMedia media, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuMediaAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetSkuMediaCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);

        // SKU-Inventory repository interface methods
        Task<SkuInventoryResponse> GetSkuInventoryByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<SkuInventoryResponse> GetSkuInventoryBySkuNoAndLocationAsync(string skuNo, long locationId, CancellationToken cancellationToken = default);
        Task<List<SkuInventoryResponse>> GetSkuInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuInventoryResponse>> GetSkuInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuInventoryResponse>> GetAllSkuInventoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuInventoryResponse>> GetSkuInventoryBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuInventoryResponse> AddSkuInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default);
        Task<SkuInventoryResponse> UpdateSkuInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuInventoryAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<int> GetTotalStockBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetSkuInventoryCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<bool> UpdateSkuStockAsync(string skuNo, long locationId, int quantityChange, CancellationToken cancellationToken = default);

        // product comment repository interface methods
        Task<ProductCommentResponse> GetProductCommentByIdAsync(
            long id,
            bool isAdmin,
            bool isDeleted,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductCommentResponse>> GetCommentsByProductIdAsync(
            bool isAdmin,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductCommentResponse>> GetProductCommentsByParentIdAsync(
            bool isAdmin,
            long ParentCommentId,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductCommentResponse> AddProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default);
        Task<ProductCommentResponse> UpdateProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default);
        Task<bool> DeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default);
        // product rate repository interface methods
        Task<ProductRateResponse> GetProductRateAsync(
            bool isAdmin,
            long productId, long userId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRateResponse>> GetRatesByProductIdAsync(
            bool isAdmin,
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRateResponse>> GetRatesByUserIdAsync(
            bool isAdmin,
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductRateResponse>> GetAllProductRatesAsync(
            bool isAdmin,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductRateResponse> AddOrUpdateProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default);
        Task<List<ProductRateResponse>> AddOrUpdateProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRatesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductRatesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<int> GetRateCountByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        // product like repository interface methods
        Task<ProductLikeResponse> GetProductLikeByProductIdAndUserIdAsync(
            bool isAdmin,
            long productId, long userId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLikeResponse>> GetProductLikesByProductIdAsync(
            bool isAdmin,
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLikeResponse>> GetProductLikesByUserIdAsync(
            bool isAdmin,
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<ProductLikeResponse>> GetAllProductLikesAsync(
            bool isAdmin,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ProductLikeResponse> AddOrUpdateProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default);
        Task<List<ProductLikeResponse>> AddOrUpdateProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikeAsync(long productId, long userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikesByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductLikesByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    }
}

namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Application.Exceptions;
    using ShopDev.Domain.Entities;
    using System;
    using ShopDev.Application.Utils;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Shared;
    using ShopDev.Application.Mapper;
    using System.Linq;

    public class ProductService : IProductService
    {
        private readonly string prefix = "products:";
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISdProductRepository _productRepository;
        private readonly ISkuRepository _skuRepository;
        private readonly ISkuSpecRepository _skuSpecRepository;
        private readonly ISkuMediaRepository _skuMediaRepository;
        private readonly ISkuInventoryRepository _skuInventoryRepository;
        private readonly ISkuAttrRepository _skuAttrRepository;
        private readonly IDiscountRepository _discountRepository;
        private readonly ILocationRepository _locationRepository;
        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly IProductDiscountRepository _productDiscountRepository;
        private readonly IProductLocationRepository _productLocationRepository;
        private readonly IProductMediaRepository _productMediaRepository;
        private readonly IProductSkuRepository _productSkuRepository;
        private readonly ICacheService _cacheService;
        private readonly IRedisCacheService _redisCacheService;
        private readonly IProductCommentRepository _productCommentRepository;
        private readonly IProductRateRepository _productRateRepository;
        private readonly IProductLikeRepository _productLikeRepository;

        public ProductService(
            ICategoryRepository categoryRepository,
            ISdProductRepository productRepository,
            ISkuRepository skuRepository,
            ISkuSpecRepository skuSpecRepository,
            ISkuMediaRepository skuMediaRepository,
            ISkuInventoryRepository skuInventoryRepository,
            ISkuAttrRepository skuAttrRepository,
            IDiscountRepository discountRepository,
            ILocationRepository locationRepository,
            IProductCategoryRepository productCategoryRepository,
            IProductDiscountRepository productDiscountRepository,
            IProductLocationRepository productLocationRepository,
            IProductMediaRepository productMediaRepository,
            IProductSkuRepository productSkuRepository,
            ICacheService cacheService,
            IRedisCacheService redisCacheService,
            IProductCommentRepository productCommentRepository,
            IProductRateRepository productRateRepository,
            IProductLikeRepository productLikeRepository
        )
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _skuRepository = skuRepository;
            _skuSpecRepository = skuSpecRepository;
            _skuMediaRepository = skuMediaRepository;
            _skuInventoryRepository = skuInventoryRepository;
            _skuAttrRepository = skuAttrRepository;
            _discountRepository = discountRepository;
            _locationRepository = locationRepository;
            _productCategoryRepository = productCategoryRepository;
            _productDiscountRepository = productDiscountRepository;
            _productLocationRepository = productLocationRepository;
            _productMediaRepository = productMediaRepository;
            _productSkuRepository = productSkuRepository;
            _cacheService = cacheService;
            _redisCacheService = redisCacheService;
            _productCommentRepository = productCommentRepository;
            _productRateRepository = productRateRepository;
            _productLikeRepository = productLikeRepository;
        }

        #region Category Methods

        public async Task<CategoryResponse> GetCategoryByIdAsync(long id, bool isAdmin, bool isActive, CancellationToken cancellationToken = default)
        {
            Category? category = await _categoryRepository.GetCategoryByIdAsync(id, isActive, cancellationToken);
            if (category == null || (isActive && !category.IsActive))
            {
                throw new AppValidationException("Category not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (isAdmin)
            {
                return ToCategoryResponseMapper.ToAdminCategoryResponse(category);
            }
            return ToCategoryResponseMapper.ToCategoryResponse(category);
        }

        public async Task<PaginationResponse<CategoryResponse>> GetAllCategoriesAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _categoryRepository.GetAllCategoriesAsync(isActive, sortBy, page, limit, cancellationToken);
            List<CategoryResponse> categoryResponses = ToCategoryResponseMapper.ToCategoryResponseList(result.Items);
            return new PaginationResponse<CategoryResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = categoryResponses
            };
        }

        public async Task<CategoryResponse> AddCategoryAsync(Category category, CancellationToken cancellationToken = default)
        {
            var addedCategory = await _categoryRepository.AddCategoryAsync(category, cancellationToken);
            return ToCategoryResponseMapper.ToCategoryResponse(addedCategory);
        }
        public async Task<List<CategoryResponse>> AddBulkCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default)
        {
            var addedCategories = await _categoryRepository.AddCategoriesAsync(categories, cancellationToken);
            return ToCategoryResponseMapper.ToCategoryResponseList(addedCategories);
        }

        public async Task<CategoryResponse> UpdateCategoryAsync(Category category, long id, CancellationToken cancellationToken = default)
        {
            Category? existCategory = await _categoryRepository.CheckCategoryExistAsync(id, cancellationToken);
            if (existCategory == null)
            {
                throw new AppValidationException("Category not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (category.Name != " ")
            {
                existCategory.Name = category.Name;
            }
            if (existCategory.Slug != " ")
            {
                existCategory.Slug = category.Slug;
            }
            if (existCategory.Description != " ")
            {
                existCategory.Description = category.Description;
            }
            if (existCategory.ParentId != 0)
            {
                existCategory.ParentId = category.ParentId;
            }
            if (existCategory.Sort != -1)
            {
                existCategory.Sort = category.Sort;
            }
            var updatedCategory = await _categoryRepository.UpdateCategoryAsync(existCategory, id, cancellationToken);
            return ToCategoryResponseMapper.ToCategoryResponse(updatedCategory);
        }
        public async Task<List<CategoryResponse>> UpdateBulkCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default)
        {
            List<Category> updatedCategories = new List<Category>();
            foreach (var category in categories)
            {
                Category? existCategory = await _categoryRepository.CheckCategoryExistAsync(category.Id, cancellationToken);
                if (existCategory == null)
                {
                    throw new AppValidationException($"Category with ID {category.Id} not found", AppErrorCode.NOT_FOUND, 404);
                }
                if (category.Name != " ")
                {
                    existCategory.Name = category.Name;
                }
                if (existCategory.Slug != " ")
                {
                    existCategory.Slug = category.Slug;
                }
                if (existCategory.Description != " ")
                {
                    existCategory.Description = category.Description;
                }
                if (existCategory.ParentId != 0)
                {
                    existCategory.ParentId = category.ParentId;
                }
                if (existCategory.Sort != -1)
                {
                    existCategory.Sort = category.Sort;
                }
                updatedCategories.Add(existCategory);
            }
            var result = await _categoryRepository.UpdateCategoriesAsync(updatedCategories, cancellationToken);
            return ToCategoryResponseMapper.ToCategoryResponseList(result);
        }

        public async Task<CategoryResponse> UpdateIsActiveCategoryAsync(bool isActive, long id, CancellationToken cancellationToken = default)
        {
            Category? existCategory = await _categoryRepository.CheckCategoryExistAsync(id, cancellationToken);
            if (existCategory == null)
            {
                throw new AppValidationException("Category not found", AppErrorCode.NOT_FOUND, 404);
            }
            existCategory.IsActive = isActive;
            var updatedCategory = await _categoryRepository.UpdateCategoryAsync(existCategory, id, cancellationToken);
            return ToCategoryResponseMapper.ToCategoryResponse(updatedCategory);
        }

        public async Task<bool> DeleteCategoryAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _categoryRepository.DeleteCategoryAsync(id, cancellationToken);
        }


        #endregion
        #region Product Methods
        public async Task<SdProductResponse> GetProductByIdAsync(long id, bool isAdmin, CancellationToken cancellationToken = default)
        {
            string cacheKey = prefix + "product:" + id;
            string lockKey = prefix + "lock:" + id;
            var product = new SdProduct();

            // ✅ Try to get from cache first
            var localCacheProduct = await _cacheService.GetAsync<SdProduct>(cacheKey);
            if (localCacheProduct != null)
            {
                // Clean up circular references
              product = localCacheProduct;
            }
            var distributedCacheProduct = await _redisCacheService.GetAsync<SdProduct>(cacheKey);
            if (distributedCacheProduct != null)
            {
                product = distributedCacheProduct;
            }
            // ✅ Cache miss - use lock to prevent cache stampede
            var (success, result) = await _redisCacheService.ExecuteWithLockAsync(
                lockKey,
                async (ct) =>
                {
                    // ✅ Double-check pattern: verify cache is still empty
                    var doubleCheckProduct = await _redisCacheService.GetAsync<SdProduct>(cacheKey);
                    if (doubleCheckProduct != null)
                    {
                        return doubleCheckProduct;
                    }

                    // ✅ Query database
                    var dbProduct = await _productRepository.GetProductByIdAsync(id, cancellationToken);
                    if (dbProduct == null)
                    {
                        throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
                    }

                    // ✅ Cache the result
                    await _cacheService.SetAsync(cacheKey, dbProduct, TimeSpan.FromMinutes(30));
                    await _redisCacheService.SetAsync(cacheKey, dbProduct, TimeSpan.FromMinutes(30));

                    return dbProduct;
                },
                lockDuration: TimeSpan.FromSeconds(30),  // Lock held for 30 seconds max
                maxRetries: 5,
                retryDelayMs: 200,
                cancellationToken
            );

            if (!success)
            {
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            }
            product = result;   
            // Clean up circular references
            foreach (var pc in product!.ProductSkus)
            {
                pc.SdProduct = null;
            }

            if (isAdmin)
            {
                return ToSdProductResponseMapper.ToAdminSdProductResponse(product);
            }
            return ToSdProductResponseMapper.ToSdProductResponse(product);
        }
        public async Task<SdProductResponse> CheckProductExistAsync(long id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(id, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            return ToSdProductResponseMapper.ToSdProductResponse(product);
        }
        public async Task<SdProductResponse> GetProductBySpuNoAsync(string spuNo, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetProductBySpuNoAsync(spuNo, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            return ToSdProductResponseMapper.ToSdProductResponse(product);
        }
        public async Task<PaginationResponse<SdProductResponse>> GetAllProductAsync(
            byte productStatus,
            bool isDeleted,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productRepository.GetAllProductAsync(productStatus, isDeleted, sortBy, page, limit, cancellationToken);
            List<SdProductResponse> products = new List<SdProductResponse>();
            foreach (var sd in result.Items)
            {
                var product = await GetProductByIdAsync(sd.Id, false, cancellationToken);
                products.Add(product);
            }
            return new PaginationResponse<SdProductResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = products
            };
        }
        public async Task<PaginationResponse<SdProductResponse>> SearchProductAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            // 🚀 Use parallel loading for better performance
            var result = await _productRepository.SearchProductWithParallelAsync(
                isDeleted, productStatus, searchBies, sortBy, page, limit, cancellationToken);

            List<SdProductResponse> products = new List<SdProductResponse>();
            foreach (var sd in result.Items)
            {
                var product = await GetProductByIdAsync(sd.Id, false, cancellationToken);
                SdProductResponse sdProduct = new SdProductResponse
                {
                    Id = product.Id,
                    SpuNo = product.SpuNo,
                    ProductName = product.ProductName,
                    ProductDesc = product.ProductDesc,
                    ProductStatus = product.ProductStatus,
                    ProductType = product.ProductType,
                    ProductAttrs = product.ProductAttrs,
                    Uom = product.Uom,
                    IsDeleted = product.IsDeleted ?? false,
                    Sort = product.Sort,
                    CreatedAt = product.CreatedAt,
                    UpdatedAt = product.UpdatedAt,
                    ShopId = product.ShopId,
                    Brand = product.Brand != null ? product.Brand : null,
                    ProductMedias = product.ProductMedias,
                    ProductCategories = new List<ProductCategoryResponse>(),
                    ProductLocations = product.ProductLocations,
                    ProductDiscounts = product.ProductDiscounts,
                    ProductSkus = product!.ProductSkus.Count > 0 ?
                        new List<ProductSkuResponse>
                        {
                            product!.ProductSkus.OrderBy(p => p!.Sku!.SkuPrice).FirstOrDefault()!
                        } :
                        new List<ProductSkuResponse>(),
                    LikesCount = product.LikesCount,
                    ProductComments = new List<ProductCommentResponse>(),
                    ProductRates = product.ProductRates
                };
                products.Add(sdProduct);
            }

            return new PaginationResponse<SdProductResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = products
            };
        }
        public async Task<SdProductResponse> AddProductAsync(SdProduct product, CancellationToken cancellationToken = default)
        {
            var added = await _productRepository.AddProductAsync(product, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(added);
        }
        public async Task<List<SdProductResponse>> AddBulkProductsAsync(List<SdProduct> products, CancellationToken cancellationToken = default)
        {
            var addedProducts = await _productRepository.AddRangeProductAsync(products, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponseList(addedProducts);
        }
        public async Task<List<SdProductResponse>> UpdateBulkProductsAsync(List<SdProduct> products, CancellationToken cancellationToken = default)
        {
            List<SdProduct> updatedProducts = new List<SdProduct>();
            foreach (var product in products)
            {
                var existingProduct = await _productRepository.CheckProductExistAsync(product.Id, cancellationToken);
                if (existingProduct == null)
                    throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
                if (product.ProductName != " ")
                    existingProduct.ProductName = product.ProductName;
                if (product.SpuNo != " ")
                    existingProduct.SpuNo = product.SpuNo;
                if (product.ProductDesc != " ")
                    existingProduct.ProductDesc = product.ProductDesc;
                if (product.ProductType != " ")
                    existingProduct.ProductType = product.ProductType;
                if (product.ProductAttrs != " ")
                    existingProduct.ProductAttrs = product.ProductAttrs;
                if (product.Uom != " ")
                    existingProduct.Uom = product.Uom;
                if (product.Sort != -1)
                    existingProduct.Sort = product.Sort;
                updatedProducts.Add(existingProduct);
            }
            var result = await _productRepository.UpdateRangeProductAsync(updatedProducts, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponseList(result);
        }
        public async Task<SdProductResponse> UpdateProductAsync(SdProduct product, CancellationToken cancellationToken = default)
        {
            var existingProduct = await _productRepository.CheckProductExistAsync(product.Id, cancellationToken);
            if (existingProduct == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            if (product.ProductName != " ")
                existingProduct.ProductName = product.ProductName;
            if (product.SpuNo != " ")
                existingProduct.SpuNo = product.SpuNo;
            if (product.ProductDesc != " ")
                existingProduct.ProductDesc = product.ProductDesc;
            if (product.ProductType != " ")
                existingProduct.ProductType = product.ProductType;
            if (product.ProductAttrs != " ")
                existingProduct.ProductAttrs = product.ProductAttrs;
            if (product.Uom != " ")
                existingProduct.Uom = product.Uom;
            if (product.Sort != -1)
                existingProduct.Sort = product.Sort;
            var updated = await _productRepository.UpdateProductAsync(existingProduct, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(updated);
        }
        public async Task<SdProductResponse> UpdateProductStatusAsync(long id, byte status, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(id, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            product.ProductStatus = status;
            var updated = await _productRepository.UpdateProductAsync(product, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(updated);
        }
        public async Task<SdProductResponse> UpdateProductShopAsync(long id, long shopId, CancellationToken cancellationToken = default)
        {

            var product = await _productRepository.CheckProductExistAsync(id, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            product.ShopId = shopId;
            var updated = await _productRepository.UpdateProductAsync(product, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(updated);
        }
        public async Task<SdProductResponse> SoftDeleteProductAsync(long id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(id, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            product.IsDeleted = true;
            var updated = await _productRepository.UpdateProductAsync(product, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(updated);
        }
        public async Task<SdProductResponse> UpdateIsDeletedAsync(long id, bool isDeleted, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(id, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            product.IsDeleted = isDeleted;
            var updated = await _productRepository.UpdateProductAsync(product, cancellationToken);
            return ToSdProductResponseMapper.ToSdProductResponse(updated);
        }
        public async Task<bool> DeleteProductAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _productRepository.DeleteProductAsync(id, cancellationToken);
        }
        #endregion
        #region SKU Methods

        public async Task<SkuResponse> GetSkuByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.GetByIdAsync(id, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return ToSkuResponseMapper.ToSkuResponse(sku);
        }

        public async Task<SkuResponse> GetSkuBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.GetBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return ToSkuResponseMapper.ToSkuResponse(sku);
        }

        public async Task<PaginationResponse<SkuResponse>> GetAllSkusAsync(byte status, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _skuRepository.GetAllSkusAsync(status, sortBy, page, limit, cancellationToken);
            var items = ToSkuResponseMapper.ToSkuResponseList(result.Items);
            return new PaginationResponse<SkuResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<SkuResponse> AddSkuAsync(Sku sku, CancellationToken cancellationToken = default)
        {
            var added = await _skuRepository.AddSkuAsync(sku, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponse(added);
        }
        public async Task<List<SkuResponse>> AddBulkSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default)
        {
            for (int i = 0; i < skus.Count; i++)
            {
                var existingSku = await _skuRepository.GetBySkuNoAsync(skus[i].SkuNo, cancellationToken);
                if (existingSku != null)
                    throw new AppValidationException($"SKU with SkuNo '{skus[i].SkuNo}' already exists.", AppErrorCode.CONFLICT_ERROR, 409);
            }
            var addedSkus = await _skuRepository.AddSkusAsync(skus, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponseList(addedSkus);
        }
        public async Task<List<SkuResponse>> UpdateBulkSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default)
        {
            List<Sku> updatedSkus = new List<Sku>();
            foreach (var sku in skus)
            {
                var existingSku = await _skuRepository.GetByIdAsync(sku.Id, cancellationToken);
                if (existingSku == null)
                    throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
                if (sku.SkuName != " ")
                    existingSku.SkuName = sku.SkuName;
                if (sku.SkuDescription != " ")
                    existingSku.SkuDescription = sku.SkuDescription;
                if (sku.SkuType != -1)
                    existingSku.SkuType = sku.SkuType;
                if (sku.Status != 255)
                    existingSku.Status = sku.Status;
                if (sku.Uom != " ")
                    existingSku.Uom = sku.Uom;
                if (sku.Sort != -1)
                    existingSku.Sort = sku.Sort;
                if (sku.SkuPrice != -1)
                    existingSku.SkuPrice = sku.SkuPrice;
                updatedSkus.Add(existingSku);
            }
            var result = await _skuRepository.UpdateSkusAsync(updatedSkus, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponseList(result);
        }
        public async Task<SkuResponse> UpdateSkuAsync(Sku sku, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.GetByIdAsync(sku.Id, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            if (sku.SkuName != " ")
                existingSku.SkuName = sku.SkuName;
            if (sku.SkuDescription != " ")
                existingSku.SkuDescription = sku.SkuDescription;
            if (sku.SkuType != -1)
                existingSku.SkuType = sku.SkuType;
            if (sku.Status != 255)
                existingSku.Status = sku.Status;
            if (sku.Uom != " ")
                existingSku.Uom = sku.Uom;
            if (sku.Sort != -1)
                existingSku.Sort = sku.Sort;
            if (sku.SkuPrice != -1)
                existingSku.SkuPrice = sku.SkuPrice;
            var updated = await _skuRepository.UpdateSkuAsync(existingSku, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponse(updated);
        }

        public async Task<SkuResponse> UpdateSkuStatusAsync(long id, byte status, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.GetByIdAsync(id, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);

            existingSku.Status = status;
            var updated = await _skuRepository.UpdateSkuAsync(existingSku, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponse(updated);
        }
        public async Task<SkuResponse> UpdateSkuSpecAsync(long id, SkuSpec skuSpec, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.CheckSkuExistAsync(id, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var checkExistingSpec = existingSku.SkuSpecs.FirstOrDefault(s => s.Id == skuSpec.Id);
            if (checkExistingSpec == null)
                throw new AppValidationException("SKU Spec not found", AppErrorCode.NOT_FOUND, 404);
            if (skuSpec.SpecName != " ")
                checkExistingSpec.SpecName = skuSpec.SpecName;
            if (skuSpec.SpecValue != " ")
                checkExistingSpec.SpecValue = skuSpec.SpecValue;
            if (skuSpec.Sort != -1)
                checkExistingSpec.Sort = skuSpec.Sort;
            await _skuSpecRepository.UpdateSpecAsync(checkExistingSpec, cancellationToken);
            existingSku.SkuSpecs.RemoveAll(s => s.Id == checkExistingSpec.Id);
            existingSku.SkuSpecs.Add(checkExistingSpec);
            return ToSkuResponseMapper.ToSkuResponse(existingSku);
        }
        public async Task<SkuResponse> UpdateManySkuSpecAsync(long id, List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.CheckSkuExistAsync(id, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            for (int i = 0; i < skuSpecs.Count; i++)
            {
                var skuSpec = skuSpecs[i];
                var existingSpec = existingSku.SkuSpecs.FirstOrDefault(s => s.Id == skuSpec.Id);
                if (existingSpec == null)
                    throw new AppValidationException("SKU Spec not found", AppErrorCode.NOT_FOUND, 404);
                if (skuSpec.SpecName != " ")
                    existingSpec.SpecName = skuSpec.SpecName;
                if (skuSpec.SpecValue != " ")
                    existingSpec.SpecValue = skuSpec.SpecValue;
                if (skuSpec.Sort != -1)
                    existingSpec.Sort = skuSpec.Sort;
            }
            await _skuSpecRepository.UpdateManySpecAsync(existingSku.SkuSpecs, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponse(existingSku);
        }

        public async Task<SkuResponse> AddSpecsToSkuAsync(string skuNo, List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var addedSpecs = await _skuSpecRepository.AddManySpecsAsync(skuSpecs, cancellationToken);
            existingSku.SkuSpecs.AddRange(addedSpecs);
            return ToSkuResponseMapper.ToSkuResponse(existingSku);
        }
        public async Task<SkuResponse> UpdateSkuAtributesAsync(string skuNo, Dictionary<string, object> attributes, CancellationToken cancellationToken = default)
        {
            var existingSku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (existingSku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            // Lấy attributes cũ (nếu có)
            var currentAttrs = string.IsNullOrEmpty(existingSku.SkuAttr!.SkuAttrs)
                ? new Dictionary<string, object>()
                : JsonSerializerHelper.FromJsonToDictionary(existingSku.SkuAttr.SkuAttrs);

            // Merge attributes cũ + mới
            foreach (var kvp in attributes)
            {
                if (kvp.Key != null && kvp.Value != null)
                {
                    currentAttrs![kvp.Key] = kvp.Value;
                }
            }

            // Convert về JSON và save
            var updatedJson = JsonSerializerHelper.DictionaryToJson(currentAttrs!);

            existingSku.SkuAttr.SkuAttrs = updatedJson;

            var updatedSku = await _skuRepository.UpdateSkuAsync(existingSku, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponse(updatedSku);
        }
        public async Task<bool> DeleteSkuAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _skuRepository.DeleteSkuAsync(id, cancellationToken);
        }

        public async Task<List<SkuResponse>> SearchSkuByNameAsync(string skuName, int page = 1, int limit = 10, CancellationToken cancellationToken = default)
        {
            var skus = await _skuRepository.SearchBySkuNameAsync(skuName, page, limit, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponseList(skus);
        }

        public async Task<List<SkuResponse>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var skus = await _skuRepository.GetSkusByProductIdAsync(productId, cancellationToken);
            return ToSkuResponseMapper.ToSkuResponseList(skus);
        }

        #endregion

        #region Discount Methods

        public async Task<DiscountResponse> GetDiscountByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var discount = await _discountRepository.GetDiscountByIdAsync(id, cancellationToken);
            if (discount == null)
                throw new AppValidationException("Discount not found", AppErrorCode.NOT_FOUND, 404);
            return ToDiscountResponseMapper.ToDiscountResponse(discount);
        }

        public async Task<DiscountResponse> GetDiscountByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            var discount = await _discountRepository.GetDiscountByCodeAsync(code, cancellationToken);
            if (discount == null)
                throw new AppValidationException("Discount not found", AppErrorCode.NOT_FOUND, 404);
            return ToDiscountResponseMapper.ToDiscountResponse(discount);
        }

        public async Task<PaginationResponse<DiscountResponse>> GetAllDiscountsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _discountRepository.GetAllDiscountsAsync(isActive, sortBy, page, limit, cancellationToken);
            var items = ToDiscountResponseMapper.ToDiscountResponseList(result.Items);
            return new PaginationResponse<DiscountResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<DiscountResponse>> SearchDiscountAsync(
            bool isActive,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _discountRepository.SearchDiscountAsync(isActive, searchBies, sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(d => ToDiscountResponseMapper.ToDiscountResponse(d)).ToList();
            return new PaginationResponse<DiscountResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<DiscountResponse> AddDiscountAsync(Discount discount, CancellationToken cancellationToken = default)
        {
            var added = await _discountRepository.AddDiscountAsync(discount, cancellationToken);
            return ToDiscountResponseMapper.ToDiscountResponse(added);
        }
        public async Task<List<DiscountResponse>> AddRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default)
        {
            var addedDiscounts = await _discountRepository.AddRangeDiscountAsync(discounts, cancellationToken);
            return ToDiscountResponseMapper.ToDiscountResponseList(addedDiscounts);
        }

        public async Task<DiscountResponse> UpdateDiscountAsync(Discount discount, CancellationToken cancellationToken = default)
        {
            var exsitDiscount = await _discountRepository.CheckDiscountExistAsync(discount.Id, cancellationToken);
            if (exsitDiscount == null)
                throw new AppValidationException("Discount not found", AppErrorCode.NOT_FOUND, 404);
            if (discount.Code != " ")
                exsitDiscount.Code = discount.Code;
            if (discount.Description != " ")
                exsitDiscount.Description = discount.Description;
            if (discount.Percentage != -1)
                exsitDiscount.Percentage = discount.Percentage;
            if (discount.Amount != -1)
                exsitDiscount.Amount = discount.Amount;
            if (discount.StartsAt != DateTime.MinValue)
                exsitDiscount.StartsAt = discount.StartsAt;
            if (discount.EndsAt != DateTime.MinValue)
                exsitDiscount.EndsAt = discount.EndsAt;
            if (discount.UsageLimit != -1)
                exsitDiscount.UsageLimit = discount.UsageLimit;
            if (discount.UsedCount != -1)
                exsitDiscount.UsedCount = discount.UsedCount;
            var updatedDiscount = await _discountRepository.UpdateDiscountAsync(discount, cancellationToken);
            return ToDiscountResponseMapper.ToDiscountResponse(updatedDiscount);
        }

        public async Task<List<DiscountResponse>> UpdateRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default)
        {
            List<Discount> updatedDiscounts = new List<Discount>();
            foreach (var discount in discounts)
            {
                var exsitDiscount = await _discountRepository.CheckDiscountExistAsync(discount.Id, cancellationToken);
                if (exsitDiscount == null)
                    throw new AppValidationException("Discount not found", AppErrorCode.NOT_FOUND, 404);
                if (discount.Code != " ")
                    exsitDiscount.Code = discount.Code;
                if (discount.Description != " ")
                    exsitDiscount.Description = discount.Description;
                if (discount.Percentage != -1)
                    exsitDiscount.Percentage = discount.Percentage;
                if (discount.Amount != -1)
                    exsitDiscount.Amount = discount.Amount;
                if (discount.StartsAt != DateTime.MinValue)
                    exsitDiscount.StartsAt = discount.StartsAt;
                if (discount.EndsAt != DateTime.MinValue)
                    exsitDiscount.EndsAt = discount.EndsAt;
                if (discount.UsageLimit != -1)
                    exsitDiscount.UsageLimit = discount.UsageLimit;
                if (discount.UsedCount != -1)
                    exsitDiscount.UsedCount = discount.UsedCount;
                updatedDiscounts.Add(exsitDiscount);
            }
            var result = await _discountRepository.UpdateRangeDiscountAsync(updatedDiscounts, cancellationToken);
            return ToDiscountResponseMapper.ToDiscountResponseList(result);
        }
        public async Task<bool> DeleteDiscountAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _discountRepository.DeleteDiscountAsync(id, cancellationToken);
        }

        public async Task<List<DiscountResponse>> GetActiveDiscountsAsync(CancellationToken cancellationToken = default)
        {
            var discounts = await _discountRepository.GetActiveDiscountsAsync(cancellationToken);
            return discounts.Select(d => ToDiscountResponseMapper.ToDiscountResponse(d)).ToList();
        }

        public async Task<List<DiscountResponse>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var discounts = await _discountRepository.GetDiscountsByProductIdAsync(productId, cancellationToken);
            return discounts.Select(d => ToDiscountResponseMapper.ToDiscountResponse(d)).ToList();
        }

        public async Task<bool> UpdateDiscountUsageCountAsync(long discountId, CancellationToken cancellationToken = default)
        {
            return await _discountRepository.UpdateUsageCountAsync(discountId, cancellationToken);
        }

        #endregion

        #region Location Methods

        public async Task<LocationResponse> GetLocationByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var location = await _locationRepository.GetLocationByIdAsync(id, cancellationToken);
            if (location == null)
                throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
            return ToLocationResponseMapper.ToLocationResponse(location);
        }

        public async Task<LocationResponse> GetLocationBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            var location = await _locationRepository.GetLocationBySlugAsync(slug, cancellationToken);
            if (location == null)
                throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
            return ToLocationResponseMapper.ToLocationResponse(location);
        }

        public async Task<PaginationResponse<LocationResponse>> GetAllLocationsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _locationRepository.GetAllLocationsAsync(isActive, sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(l => ToLocationResponseMapper.ToLocationResponse(l)).ToList();
            return new PaginationResponse<LocationResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<LocationResponse>> SearchLocationAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _locationRepository.SearchLocationAsync(isActive, searchBies, sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(l => ToLocationResponseMapper.ToLocationResponse(l)).ToList();
            return new PaginationResponse<LocationResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<LocationResponse> AddLocationAsync(Location location, CancellationToken cancellationToken = default)
        {
            var added = await _locationRepository.AddLocationAsync(location, cancellationToken);
            return ToLocationResponseMapper.ToLocationResponse(added);
        }
        public async Task<List<LocationResponse>> AddRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default)
        {
            var addedLocations = await _locationRepository.AddRangeLocationAsync(locations, cancellationToken);
            return ToLocationResponseMapper.ToLocationResponseList(addedLocations);
        }

        public async Task<LocationResponse> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default)
        {
            var existLocation = await _locationRepository.CheckLocationExistAsync(location.Id, cancellationToken);
            if (existLocation == null)
                throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
            if (location.Name != " ")
                existLocation.Name = location.Name;
            if (location.Slug != " ")
                existLocation.Slug = location.Slug;
            if (location.Address != " ")
                existLocation.Address = location.Address;
            if (location.City != " ")
                existLocation.City = location.City;
            if (location.State != " ")
                existLocation.State = location.State;
            if (location.Country != " ")
                existLocation.Country = location.Country;
            if (location.Lat != null)
                existLocation.Lat = location.Lat;
            if (location.Lng != null)
                existLocation.Lng = location.Lng;
            var updated = await _locationRepository.UpdateLocationAsync(location, cancellationToken);
            return ToLocationResponseMapper.ToLocationResponse(updated);
        }
        public async Task<List<LocationResponse>> UpdateRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default)
        {
            List<Location> updatedLocations = new List<Location>();
            foreach (var location in locations)
            {
                var existLocation = await _locationRepository.CheckLocationExistAsync(location.Id, cancellationToken);
                if (existLocation == null)
                    throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
                if (location.Name != " ")
                    existLocation.Name = location.Name;
                if (location.Slug != " ")
                    existLocation.Slug = location.Slug;
                if (location.Address != " ")
                    existLocation.Address = location.Address;
                if (location.City != " ")
                    existLocation.City = location.City;
                if (location.State != " ")
                    existLocation.State = location.State;
                if (location.Country != " ")
                    existLocation.Country = location.Country;
                if (location.Lat != null)
                    existLocation.Lat = location.Lat;
                if (location.Lng != null)
                    existLocation.Lng = location.Lng;
                updatedLocations.Add(existLocation);
            }
            var result = await _locationRepository.UpdateRangeLocationAsync(updatedLocations, cancellationToken);
            return ToLocationResponseMapper.ToLocationResponseList(result);
        }
        public async Task<LocationResponse> UpdateIsActiveLocationAsync(bool isActive, long id, CancellationToken cancellationToken = default)
        {
            var existLocation = await _locationRepository.CheckLocationExistAsync(id, cancellationToken);
            if (existLocation == null)
                throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
            existLocation.IsActive = isActive;
            var updatedLocation = await _locationRepository.UpdateLocationAsync(existLocation, cancellationToken);
            return ToLocationResponseMapper.ToLocationResponse(updatedLocation);
        }
        public async Task<bool> DeleteLocationAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _locationRepository.DeleteLocationAsync(id, cancellationToken);
        }

        public async Task<List<LocationResponse>> GetLocationsByCountryAsync(string country, CancellationToken cancellationToken = default)
        {
            var locations = await _locationRepository.GetLocationsByCountryAsync(country, cancellationToken);
            return locations.Select(l => ToLocationResponseMapper.ToLocationResponse(l)).ToList();
        }

        public async Task<List<LocationResponse>> GetLocationsByCityAsync(string city, CancellationToken cancellationToken = default)
        {
            var locations = await _locationRepository.GetLocationsByCityAsync(city, cancellationToken);
            return locations.Select(l => ToLocationResponseMapper.ToLocationResponse(l)).ToList();
        }

        #endregion

        #region Product-Category Methods

        public async Task<ProductCategoryResponse> GetProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default)
        {
            var pc = await _productCategoryRepository.GetProductCategoryAsync(productId, categoryId, cancellationToken);
            if (pc == null)
                throw new AppValidationException("Product category not found", AppErrorCode.NOT_FOUND, 404);
            return ToProductCategoryResponseMapper.ToProductCategoryResponse(pc);
        }

        public async Task<List<ProductCategoryResponse>> GetCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productCategoryRepository.GetCategoriesByProductIdAsync(productId, cancellationToken);
            return items.Select(pc => ToProductCategoryResponseMapper.ToProductCategoryResponse(pc)).ToList();
        }

        public async Task<PaginationResponse<SdProductResponse>> GetProductsByCategoryIdAsync(long categoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            byte product_status = 1,
            bool is_deleted = false,
            CancellationToken cancellationToken = default)
        {
            var pageProducsts = await _productCategoryRepository.GetProductsByCategoryIdAsync(categoryId, sortBy, page, limit, product_status, is_deleted, cancellationToken);
            List<SdProductResponse> products = new List<SdProductResponse>();
            foreach (var sd in pageProducsts.Items)
            {
                var product = await GetProductByIdAsync(sd.Id, false, cancellationToken);
                products.Add(product);
            }
            return new PaginationResponse<SdProductResponse>
            {
                CurrentPage = pageProducsts.CurrentPage,
                PageSize = pageProducsts.PageSize,
                TotalItems = pageProducsts.TotalItems,
                TotalPages = pageProducsts.TotalPages,
                Items = products
            };
        }

        public async Task<PaginationResponse<ProductCategoryResponse>> GetAllProductCategoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productCategoryRepository.GetAllProductCategoriesAsync(sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(pc => ToProductCategoryResponseMapper.ToProductCategoryResponse(pc)).ToList();
            return new PaginationResponse<ProductCategoryResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<ProductCategoryResponse> AddProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default)
        {
            var added = await _productCategoryRepository.AddProductCategoryAsync(productCategory, cancellationToken);
            return ToProductCategoryResponseMapper.ToProductCategoryResponse(added);
        }
        public async Task<List<ProductCategoryResponse>> AddProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default)
        {
            var addedProductCategories = await _productCategoryRepository.AddProductCategoriesAsync(productCategories, cancellationToken);
            return ToProductCategoryResponseMapper.ToProductCategoryResponseList(addedProductCategories);
        }

        public async Task<ProductCategoryResponse> UpdateProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default)
        {
            var updated = await _productCategoryRepository.UpdateProductCategoryAsync(productCategory, cancellationToken);
            return ToProductCategoryResponseMapper.ToProductCategoryResponse(updated);
        }
        public async Task<List<ProductCategoryResponse>> UpdateProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default)
        {
            var updatedProductCategories = await _productCategoryRepository.UpdateProductCategoriesAsync(productCategories, cancellationToken);
            return ToProductCategoryResponseMapper.ToProductCategoryResponseList(updatedProductCategories);
        }

        public async Task<bool> DeleteProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default)
        {
            return await _productCategoryRepository.DeleteProductCategoryAsync(productId, categoryId, cancellationToken);
        }

        public async Task<bool> DeleteProductCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productCategoryRepository.DeleteProductCategoriesByProductIdAsync(productId, cancellationToken);
        }

        public async Task<int> GetCategoryCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productCategoryRepository.GetCategoryCountByProductIdAsync(productId, cancellationToken);
        }

        #endregion

        #region Product-Discount Methods

        public async Task<ProductDiscountResponse> GetProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default)
        {
            var pd = await _productDiscountRepository.GetProductDiscountAsync(productId, discountId, cancellationToken);
            if (pd == null)
                throw new AppValidationException("Product discount not found", AppErrorCode.NOT_FOUND, 404);
            return ToProductDiscountResponseMapper.ToProductDiscountResponse(pd);
        }

        public async Task<List<ProductDiscountResponse>> GetProductsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default)
        {
            var items = await _productDiscountRepository.GetProductsByDiscountIdAsync(discountId, cancellationToken);
            return items.Select(pd => ToProductDiscountResponseMapper.ToProductDiscountResponse(pd)).ToList();
        }

        public async Task<PaginationResponse<ProductDiscountResponse>> GetAllProductDiscountsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productDiscountRepository.GetAllProductDiscountsAsync(sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(pd => ToProductDiscountResponseMapper.ToProductDiscountResponse(pd)).ToList();
            return new PaginationResponse<ProductDiscountResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<ProductDiscountResponse> AddProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default)
        {
            var added = await _productDiscountRepository.AddProductDiscountAsync(productDiscount, cancellationToken);
            return ToProductDiscountResponseMapper.ToProductDiscountResponse(added);
        }
        public async Task<List<ProductDiscountResponse>> AddProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default)
        {
            var addedProductDiscounts = await _productDiscountRepository.AddProductDiscountsAsync(productDiscounts, cancellationToken);
            return ToProductDiscountResponseMapper.ToProductDiscountResponseList(addedProductDiscounts);
        }
        public async Task<List<ProductDiscountResponse>> UpdateProductDiscountsAsync(List<ProductDiscount> productDiscounts, CancellationToken cancellationToken = default)
        {
            var updatedProductDiscounts = await _productDiscountRepository.UpdateProductDiscountsAsync(productDiscounts, cancellationToken);
            return ToProductDiscountResponseMapper.ToProductDiscountResponseList(updatedProductDiscounts);
        }

        public async Task<ProductDiscountResponse> UpdateProductDiscountAsync(ProductDiscount productDiscount, CancellationToken cancellationToken = default)
        {
            var updated = await _productDiscountRepository.UpdateProductDiscountAsync(productDiscount, cancellationToken);
            return ToProductDiscountResponseMapper.ToProductDiscountResponse(updated);
        }

        public async Task<bool> DeleteProductDiscountAsync(long productId, long discountId, CancellationToken cancellationToken = default)
        {
            return await _productDiscountRepository.DeleteProductDiscountAsync(productId, discountId, cancellationToken);
        }

        public async Task<bool> DeleteProductDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productDiscountRepository.DeleteProductDiscountsByProductIdAsync(productId, cancellationToken);
        }
        public async Task<bool> DeleteProductDiscountsByDiscountIdAsync(long discountId, CancellationToken cancellationToken = default)
        {
            return await _productDiscountRepository.DeleteProductDiscountsByDiscountIdAsync(discountId, cancellationToken);
        }

        public async Task<int> GetDiscountCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productDiscountRepository.GetDiscountCountByProductIdAsync(productId, cancellationToken);
        }

        public async Task<List<ProductDiscountResponse>> GetActiveProductDiscountsAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productDiscountRepository.GetActiveProductDiscountsAsync(productId, cancellationToken);
            return items.Select(pd => ToProductDiscountResponseMapper.ToProductDiscountResponse(pd)).ToList();
        }

        #endregion

        #region Product-Location Methods

        public async Task<ProductLocationResponse> GetProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default)
        {
            var pl = await _productLocationRepository.GetProductLocationAsync(productId, locationId, cancellationToken);
            if (pl == null)
                throw new AppValidationException("Product location not found", AppErrorCode.NOT_FOUND, 404);
            return ToProductLocationResponseMapper.ToProductLocationResponse(pl);
        }

        public async Task<List<ProductLocationResponse>> GetLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productLocationRepository.GetLocationsByProductIdAsync(productId, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponseList(items);
        }

        public async Task<List<ProductLocationResponse>> GetProductsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            var items = await _productLocationRepository.GetProductsByLocationIdAsync(locationId, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponseList(items);
        }

        public async Task<PaginationResponse<ProductLocationResponse>> GetAllProductLocationsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productLocationRepository.GetAllProductLocationsAsync(sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(pl => ToProductLocationResponseMapper.ToProductLocationResponse(pl)).ToList();
            return new PaginationResponse<ProductLocationResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<ProductLocationResponse> AddProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default)
        {
            var added = await _productLocationRepository.AddProductLocationAsync(productLocation, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponse(added);
        }

        public async Task<List<ProductLocationResponse>> AddProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default)
        {
            var addedProductLocations = await _productLocationRepository.AddProductLocationsAsync(productLocations, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponseList(addedProductLocations);
        }
        public async Task<List<ProductLocationResponse>> UpdateProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default)
        {
            var updatedProductLocations = await _productLocationRepository.UpdateProductLocationsAsync(productLocations, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponseList(updatedProductLocations);
        }

        public async Task<ProductLocationResponse> UpdateProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default)
        {
            var updated = await _productLocationRepository.UpdateProductLocationAsync(productLocation, cancellationToken);
            return ToProductLocationResponseMapper.ToProductLocationResponse(updated);
        }

        public async Task<bool> DeleteProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default)
        {
            return await _productLocationRepository.DeleteProductLocationAsync(productId, locationId, cancellationToken);
        }

        public async Task<bool> DeleteProductLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productLocationRepository.DeleteProductLocationsByProductIdAsync(productId, cancellationToken);
        }

        public async Task<int> GetLocationCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productLocationRepository.GetLocationCountByProductIdAsync(productId, cancellationToken);
        }

        #endregion

        #region Product-Media Methods

        public async Task<ProductMediaResponse> GetProductMediaByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var media = await _productMediaRepository.GetMediaByIdAsync(id, cancellationToken);
            if (media == null)
                throw new AppValidationException("Product media not found", AppErrorCode.NOT_FOUND, 404);
            return ToProductMediaResponseMapper.ToProductMediaResponse(media);
        }

        public async Task<List<ProductMediaResponse>> GetMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productMediaRepository.GetMediaByProductIdAsync(productId, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponseList(items);
        }

        public async Task<List<ProductMediaResponse>> GetImagesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productMediaRepository.GetImagesByProductIdAsync(productId, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponseList(items);
        }

        public async Task<List<ProductMediaResponse>> GetVideosByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var items = await _productMediaRepository.GetVideosByProductIdAsync(productId, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponseList(items);
        }

        public async Task<PaginationResponse<ProductMediaResponse>> GetAllProductMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productMediaRepository.GetAllProductMediaAsync(sortBy, page, limit, cancellationToken);
            var items = ToProductMediaResponseMapper.ToProductMediaResponseList(result.Items);
            return new PaginationResponse<ProductMediaResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<ProductMediaResponse>> GetMediaByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productMediaRepository.GetMediaByProductIdPaginatedAsync(productId, sortBy, page, limit, cancellationToken);
            var items = ToProductMediaResponseMapper.ToProductMediaResponseList(result.Items);
            return new PaginationResponse<ProductMediaResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<ProductMediaResponse> AddProductMediaAsync(ProductMedia media, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(media.ProductId, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            var added = await _productMediaRepository.AddMediaAsync(media, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponse(added);
        }
        public async Task<List<ProductMediaResponse>> AddProductMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default)
        {
            mediaList.ForEach(media =>
            {
                var product = _productRepository.CheckProductExistAsync(media.ProductId, cancellationToken).Result;
                if (product == null)
                    throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            });
            var addedMedias = await _productMediaRepository.AddMediaRangeAsync(mediaList, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponseList(addedMedias);
        }
        public async Task<List<ProductMediaResponse>> UpdateProductMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default)
        {
            List<ProductMedia> updatedMedias = new List<ProductMedia>();
            foreach (var media in mediaList)
            {
                var product = await _productRepository.CheckProductExistAsync(media.ProductId, cancellationToken);
                if (product == null)
                    throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
                var existingMedia = await _productMediaRepository.GetMediaByIdAsync(media.Id, cancellationToken);
                if (existingMedia == null)
                    throw new AppValidationException("Product media not found", AppErrorCode.NOT_FOUND, 404);
                if (media.ProductId != 0)
                    existingMedia.ProductId = media.ProductId;
                if (media.MediaType != " ")
                    existingMedia.MediaType = media.MediaType;
                if (media.Url != " ")
                    existingMedia.Url = media.Url;
                if (media.ThumbnailUrl != " ")
                    existingMedia.ThumbnailUrl = media.ThumbnailUrl;
                updatedMedias.Add(existingMedia);
            }
            var result = await _productMediaRepository.UpdateMediaRangeAsync(updatedMedias, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponseList(result);
        }

        public async Task<ProductMediaResponse> UpdateProductMediaAsync(ProductMedia media, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.CheckProductExistAsync(media.ProductId, cancellationToken);
            if (product == null)
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            var existingMedia = await _productMediaRepository.GetMediaByIdAsync(media.Id, cancellationToken);
            if (existingMedia == null)
                throw new AppValidationException("Product media not found", AppErrorCode.NOT_FOUND, 404);
            if (media.ProductId != 0)
                existingMedia.ProductId = media.ProductId;
            if (media.MediaType != " ")
                existingMedia.MediaType = media.MediaType;
            if (media.Url != " ")
                existingMedia.Url = media.Url;
            if (media.ThumbnailUrl != " ")
                existingMedia.ThumbnailUrl = media.ThumbnailUrl;
            var updated = await _productMediaRepository.UpdateMediaAsync(existingMedia, cancellationToken);
            return ToProductMediaResponseMapper.ToProductMediaResponse(updated);
        }

        public async Task<bool> DeleteProductMediaAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _productMediaRepository.DeleteMediaAsync(id, cancellationToken);
        }

        public async Task<bool> DeleteMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productMediaRepository.DeleteMediaByProductIdAsync(productId, cancellationToken);
        }

        public async Task<int> GetMediaCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productMediaRepository.GetMediaCountByProductIdAsync(productId, cancellationToken);
        }

        #endregion

        #region Product-SKU Methods

        public async Task<ProductSkuResponse> GetProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default)
        {
            var ps = await _productSkuRepository.GetProductSkuAsync(productId, skuId, cancellationToken);
            if (ps == null)
                throw new AppValidationException("Product SKU not found", AppErrorCode.NOT_FOUND, 404);
            return ToProductSkuResponseMapper.ToProductSkuResponse(ps);
        }

        public async Task<List<ProductSkuResponse>> GetProductsBySkuIdAsync(long skuId, CancellationToken cancellationToken = default)
        {
            var items = await _productSkuRepository.GetProductsBySkuIdAsync(skuId, cancellationToken);
            return ToProductSkuResponseMapper.ToProductSkuResponseList(items);
        }

        public async Task<PaginationResponse<ProductSkuResponse>> GetAllProductSkusAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productSkuRepository.GetAllProductSkusAsync(sortBy, page, limit, cancellationToken);
            var items = ToProductSkuResponseMapper.ToProductSkuResponseList(result.Items);
            return new PaginationResponse<ProductSkuResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<ProductSkuResponse>> GetSkusByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _productSkuRepository.GetSkusByProductIdPaginatedAsync(productId, sortBy, page, limit, cancellationToken);
            var items = ToProductSkuResponseMapper.ToProductSkuResponseList(result.Items);
            return new PaginationResponse<ProductSkuResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<ProductSkuResponse> AddProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default)
        {
            var added = await _productSkuRepository.AddProductSkuAsync(productSku, cancellationToken);
            return ToProductSkuResponseMapper.ToProductSkuResponse(added);
        }
        public async Task<List<ProductSkuResponse>> AddProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default)
        {
            var addedProductSkus = await _productSkuRepository.AddProductSkusAsync(productSkus, cancellationToken);
            return ToProductSkuResponseMapper.ToProductSkuResponseList(addedProductSkus);
        }
        public async Task<List<ProductSkuResponse>> UpdateProductSkusAsync(List<ProductSku> productSkus, CancellationToken cancellationToken = default)
        {
            var updatedProductSkus = await _productSkuRepository.UpdateProductSkusAsync(productSkus, cancellationToken);
            return ToProductSkuResponseMapper.ToProductSkuResponseList(updatedProductSkus);
        }

        public async Task<ProductSkuResponse> UpdateProductSkuAsync(ProductSku productSku, CancellationToken cancellationToken = default)
        {
            var updated = await _productSkuRepository.UpdateProductSkuAsync(productSku, cancellationToken);
            return ToProductSkuResponseMapper.ToProductSkuResponse(updated);
        }

        public async Task<bool> DeleteProductSkuAsync(long productId, long skuId, CancellationToken cancellationToken = default)
        {
            return await _productSkuRepository.DeleteProductSkuAsync(productId, skuId, cancellationToken);
        }

        public async Task<bool> DeleteProductSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productSkuRepository.DeleteProductSkusByProductIdAsync(productId, cancellationToken);
        }

        public async Task<int> GetSkuCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productSkuRepository.GetSkuCountByProductIdAsync(productId, cancellationToken);
        }

        #endregion

        #region SKU-Media Methods

        public async Task<SkuMediaResponse> GetSkuMediaByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var media = await _skuMediaRepository.GetMediaByIdAsync(id, cancellationToken);
            if (media == null)
                throw new AppValidationException("SKU media not found", AppErrorCode.NOT_FOUND, 404);
            return ToSkuMediaResponseMapper.ToSkuMediaResponse(media);
        }

        public async Task<List<SkuMediaResponse>> GetSkuMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var items = await _skuMediaRepository.GetMediaBySkuNoAsync(skuNo, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponseList(items);
        }

        public async Task<List<SkuMediaResponse>> GetSkuImagesBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var items = await _skuMediaRepository.GetImagesBySkuNoAsync(skuNo, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponseList(items);
        }

        public async Task<List<SkuMediaResponse>> GetSkuVideosBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var items = await _skuMediaRepository.GetVideosBySkuNoAsync(skuNo, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponseList(items);
        }

        public async Task<PaginationResponse<SkuMediaResponse>> GetAllSkuMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _skuMediaRepository.GetAllMediaAsync(sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(m => ToSkuMediaResponseMapper.ToSkuMediaResponse(m)).ToList();
            return new PaginationResponse<SkuMediaResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<SkuMediaResponse>> GetSkuMediaBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _skuMediaRepository.GetMediaBySkuNoPaginatedAsync(skuNo, sortBy, page, limit, cancellationToken);
            var items = ToSkuMediaResponseMapper.ToSkuMediaResponseList(result.Items);
            return new PaginationResponse<SkuMediaResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<SkuMediaResponse> AddSkuMediaAsync(SkuMedia media, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(media.SkuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var added = await _skuMediaRepository.AddMediaAsync(media, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponse(added);
        }
        public async Task<List<SkuMediaResponse>> AddSkuMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default)
        {
            foreach (var media in mediaList)
            {
                var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(media.SkuNo, cancellationToken);
                if (sku == null)
                    throw new AppValidationException($"SKU not found for SkuNo: {media.SkuNo}", AppErrorCode.NOT_FOUND, 404);
            }
            var addedMedias = await _skuMediaRepository.AddMediaRangeAsync(mediaList, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponseList(addedMedias);
        }
        public async Task<SkuMediaResponse> UpdateSkuMediaAsync(SkuMedia media, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(media.SkuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var existingMedia = await _skuMediaRepository.GetMediaByIdAsync(media.Id, cancellationToken);
            if (existingMedia == null)
                throw new AppValidationException("SKU media not found", AppErrorCode.NOT_FOUND, 404);
            if (media.MediaType != " ")
                existingMedia.MediaType = media.MediaType;
            if (media.Url != " ")
                existingMedia.Url = media.Url;
            if (media.ThumbnailUrl != " ")
                existingMedia.ThumbnailUrl = media.ThumbnailUrl;
            var updated = await _skuMediaRepository.UpdateMediaAsync(existingMedia, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponse(updated);
        }
        public async Task<List<SkuMediaResponse>> UpdateSkuMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default)
        {
            List<SkuMedia> updatedMedias = new List<SkuMedia>();
            foreach (var media in mediaList)
            {
                var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(media.SkuNo, cancellationToken);
                if (sku == null)
                    throw new AppValidationException($"SKU not found for SkuNo: {media.SkuNo}", AppErrorCode.NOT_FOUND, 404);
                var existingMedia = await _skuMediaRepository.GetMediaByIdAsync(media.Id, cancellationToken);
                if (existingMedia == null)
                    throw new AppValidationException("SKU media not found", AppErrorCode.NOT_FOUND, 404);
                if (media.MediaType != " ")
                    existingMedia.MediaType = media.MediaType;
                if (media.Url != " ")
                    existingMedia.Url = media.Url;
                if (media.ThumbnailUrl != " ")
                    existingMedia.ThumbnailUrl = media.ThumbnailUrl;
                updatedMedias.Add(existingMedia);
            }
            var result = await _skuMediaRepository.UpdateMediaRangeAsycn(updatedMedias, cancellationToken);
            return ToSkuMediaResponseMapper.ToSkuMediaResponseList(result);
        }

        public async Task<bool> DeleteSkuMediaAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _skuMediaRepository.DeleteMediaAsync(id, cancellationToken);
        }

        public async Task<bool> DeleteSkuMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return await _skuMediaRepository.DeleteMediaBySkuNoAsync(skuNo, cancellationToken);
        }

        public async Task<int> GetSkuMediaCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return await _skuMediaRepository.GetMediaCountBySkuNoAsync(skuNo, cancellationToken);
        }

        #endregion

        #region SKU-Inventory Methods

        public async Task<SkuInventoryResponse> GetSkuInventoryByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var inventory = await _skuInventoryRepository.GetInventoryByIdAsync(id, cancellationToken);
            if (inventory == null)
                throw new AppValidationException("SKU inventory not found", AppErrorCode.NOT_FOUND, 404);
            return ToSkuInventoryResponseMapper.ToSkuInventoryResponse(inventory);
        }

        public async Task<SkuInventoryResponse> GetSkuInventoryBySkuNoAndLocationAsync(string skuNo, long locationId, CancellationToken cancellationToken = default)
        {
            var inventory = await _skuInventoryRepository.GetInventoryBySkuNoAndLocationAsync(skuNo, locationId, cancellationToken);
            if (inventory == null)
                throw new AppValidationException("SKU inventory not found", AppErrorCode.NOT_FOUND, 404);
            return ToSkuInventoryResponseMapper.ToSkuInventoryResponse(inventory);
        }

        public async Task<List<SkuInventoryResponse>> GetSkuInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var items = await _skuInventoryRepository.GetInventoryBySkuNoAsync(skuNo, cancellationToken);
            return items.Select(i => ToSkuInventoryResponseMapper.ToSkuInventoryResponse(i)).ToList();
        }

        public async Task<List<SkuInventoryResponse>> GetSkuInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            var items = await _skuInventoryRepository.GetInventoryByLocationIdAsync(locationId, cancellationToken);
            return items.Select(i => ToSkuInventoryResponseMapper.ToSkuInventoryResponse(i)).ToList();
        }

        public async Task<PaginationResponse<SkuInventoryResponse>> GetAllSkuInventoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var result = await _skuInventoryRepository.GetAllInventoriesAsync(sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(i => ToSkuInventoryResponseMapper.ToSkuInventoryResponse(i)).ToList();
            return new PaginationResponse<SkuInventoryResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<SkuInventoryResponse>> GetSkuInventoryBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var result = await _skuInventoryRepository.GetInventoryBySkuNoPaginatedAsync(skuNo, sortBy, page, limit, cancellationToken);
            var items = result.Items.Select(i => ToSkuInventoryResponseMapper.ToSkuInventoryResponse(i)).ToList();
            return new PaginationResponse<SkuInventoryResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }

        public async Task<SkuInventoryResponse> AddSkuInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(inventory.SkuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var locationExists = await _locationRepository.CheckLocationExistAsync(inventory.LocationId, cancellationToken);
            if (locationExists == null)
                throw new AppValidationException("Location not found", AppErrorCode.NOT_FOUND, 404);
            var added = await _skuInventoryRepository.AddInventoryAsync(inventory, cancellationToken);
            return ToSkuInventoryResponseMapper.ToSkuInventoryResponse(added);
        }

        public async Task<SkuInventoryResponse> UpdateSkuInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(inventory.SkuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            var existingInventory = await _skuInventoryRepository.GetInventoryByIdAsync(inventory.Id, cancellationToken);
            if (existingInventory == null)
                throw new AppValidationException("SKU inventory not found", AppErrorCode.NOT_FOUND, 404);
            if (inventory.LocationId != -1)
                existingInventory.LocationId = inventory.LocationId;
            if (inventory.Uom != " ")
                existingInventory.Uom = inventory.Uom;
            SkuInventory? updated = await _skuInventoryRepository.UpdateInventoryAsync(existingInventory, cancellationToken);
            return ToSkuInventoryResponseMapper.ToSkuInventoryResponse(updated);
        }

        public async Task<bool> DeleteSkuInventoryAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _skuInventoryRepository.DeleteInventoryAsync(id, cancellationToken);
        }

        public async Task<bool> DeleteSkuInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return await _skuInventoryRepository.DeleteInventoryBySkuNoAsync(skuNo, cancellationToken);
        }

        public async Task<bool> DeleteSkuInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            return await _skuInventoryRepository.DeleteInventoryByLocationIdAsync(locationId, cancellationToken);
        }

        public async Task<int> GetTotalStockBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var sku = await _skuRepository.CheckSkuExistBySkuNoAsync(skuNo, cancellationToken);
            if (sku == null)
                throw new AppValidationException("SKU not found", AppErrorCode.NOT_FOUND, 404);
            return await _skuInventoryRepository.GetTotalStockBySkuNoAsync(skuNo, cancellationToken);
        }

        public async Task<int> GetSkuInventoryCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _skuInventoryRepository.GetInventoryCountBySkuNoAsync(skuNo, cancellationToken);
        }

        public async Task<bool> UpdateSkuStockAsync(string skuNo, long locationId, int quantityChange, CancellationToken cancellationToken = default)
        {
            return await _skuInventoryRepository.UpdateStockAsync(skuNo, locationId, quantityChange, cancellationToken);
        }

        #endregion

        #region product-comment Methods
        public async Task<ProductCommentResponse> GetProductCommentByIdAsync(long id, bool isAdmin, bool isDeleted, CancellationToken cancellationToken = default)
        {
            var comment = await _productCommentRepository.GetProductCommentByIdAsync(id, isDeleted, cancellationToken);
            if (comment == null)
                throw new AppValidationException("Product comment not found", AppErrorCode.NOT_FOUND, 404);
            var response = isAdmin ? ToProductCommentResponseMapper.ToAdminProductCommentResponse(comment)
                : ToProductCommentResponseMapper.ToProductCommentResponse(comment);
            return response;
        }
        public async Task<PaginationResponse<ProductCommentResponse>> GetCommentsByProductIdAsync(
            bool isAdmin,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productCommentRepository.GetCommentsByProductIdAsync(
                productId,
                isDeleted,
                sortBy,
                page,
                limit,
                cancellationToken);
            var items = isAdmin ?
                ToProductCommentResponseMapper.ToAdminProductCommentResponseList(result.Items) :
                ToProductCommentResponseMapper.ToProductCommentResponseList(result.Items);
            return new PaginationResponse<ProductCommentResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<ProductCommentResponse>> GetProductCommentsByParentIdAsync(
            bool isAdmin,
            long parentCommentId,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productCommentRepository.GetProductCommentsByParentIdAsync(
                parentCommentId,
                productId,
                isDeleted,
                sortBy,
                page,
                limit,
                cancellationToken);
            var items = isAdmin ?
                ToProductCommentResponseMapper.ToAdminProductCommentResponseList(result.Items) :
                ToProductCommentResponseMapper.ToProductCommentResponseList(result.Items);
            return new PaginationResponse<ProductCommentResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<ProductCommentResponse> AddProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default)
        {
            var added = await _productCommentRepository.AddProductCommentAsync(comment, cancellationToken);
            return ToProductCommentResponseMapper.ToProductCommentResponse(added);
        }
        public async Task<ProductCommentResponse> UpdateProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default)
        {
            var existingComment = await _productCommentRepository.GetProductCommentByIdAsync(comment.Id, false, cancellationToken);
            if (existingComment == null)
                throw new AppValidationException("Product comment not found", AppErrorCode.NOT_FOUND, 404);
            if (comment.Content != " ")
                existingComment.Content = comment.Content;
            if (comment.Images != null && comment.Images.Count > 0)
                existingComment.Images = comment.Images;
            if (comment.Videos != null && comment.Videos.Count > 0)
                existingComment.Videos = comment.Videos;
            if (comment.IsDeleted != existingComment.IsDeleted)
                existingComment.IsDeleted = comment.IsDeleted;
            var updated = await _productCommentRepository.UpdateProductCommentAsync(existingComment, cancellationToken);
            return ToProductCommentResponseMapper.ToProductCommentResponse(updated);
        }
        public async Task<bool> SoftDeleteProductCommentAsync(long commentId, ProductComment comment, CancellationToken cancellationToken = default)
        {
            return await _productCommentRepository.SoftDeleteProductCommentAsync(commentId, comment, cancellationToken);
        }
        public async Task<bool> DeleteProductCommentAsync(long commentId, ProductComment comment, CancellationToken cancellationToken = default)
        {
            return await _productCommentRepository.DeleteProductCommentAsync(commentId, comment, cancellationToken);
        }
        #endregion
        #region product rate Methods
        public async Task<ProductRateResponse> GetProductRateAsync(bool isAdmin, long productId, long userId, CancellationToken cancellationToken = default)
        {
            var rate = await _productRateRepository.GetProductRateAsync(productId, userId, cancellationToken);
            if (rate == null)
                throw new AppValidationException("Product rate not found", AppErrorCode.NOT_FOUND, 404);
            return isAdmin ? ToProductRateResponseMapper.ToAdminProductRateResponse(rate)
                : ToProductRateResponseMapper.ToProductRateResponse(rate);
        }
        public async Task<PaginationResponse<ProductRateResponse>> GetRatesByProductIdAsync(
            bool isAdmin,
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productRateRepository.GetRatesByProductIdAsync(
                productId,
                sortBy,
                page,
                limit,
                cancellationToken);
            var items = isAdmin ?
                ToProductRateResponseMapper.ToAdminProductRateResponseList(result.Items) :
                ToProductRateResponseMapper.ToProductRateResponseList(result.Items);
            return new PaginationResponse<ProductRateResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<ProductRateResponse>> GetRatesByUserIdAsync(
            bool isAdmin,
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productRateRepository.GetRatesByUserIdAsync(userId, sortBy, page, limit, cancellationToken);
            var items = isAdmin ?
                ToProductRateResponseMapper.ToAdminProductRateResponseList(result.Items) :
                ToProductRateResponseMapper.ToProductRateResponseList(result.Items);
            return new PaginationResponse<ProductRateResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<ProductRateResponse>> GetAllProductRatesAsync(
            bool isAdmin,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productRateRepository.GetAllProductRatesAsync(sortBy, page, limit, cancellationToken);
            var items = isAdmin ?
                ToProductRateResponseMapper.ToAdminProductRateResponseList(result.Items) :
                ToProductRateResponseMapper.ToProductRateResponseList(result.Items);
            return new PaginationResponse<ProductRateResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<ProductRateResponse> AddOrUpdateProductRateAsync(ProductRate productRate, CancellationToken cancellationToken = default)
        {
            var existingRate = await _productRateRepository.GetProductRateAsync(productRate.ProductId, productRate.UserId, cancellationToken);
            if (existingRate != null)
            {
                existingRate.Rating = productRate.Rating;
                var updated = await _productRateRepository.UpdateProductRateAsync(existingRate, cancellationToken);
                return ToProductRateResponseMapper.ToProductRateResponse(updated);
            }
            else
            {
                var added = await _productRateRepository.AddProductRateAsync(productRate, cancellationToken);
                return ToProductRateResponseMapper.ToProductRateResponse(added);
            }
        }
        public async Task<List<ProductRateResponse>> AddOrUpdateProductRatesAsync(List<ProductRate> productRates, CancellationToken cancellationToken = default)
        {
            List<ProductRate> ratesToAdd = new List<ProductRate>();
            List<ProductRate> ratesToUpdate = new List<ProductRate>();
            foreach (var rate in productRates)
            {
                var existingRate = await _productRateRepository.GetProductRateAsync(rate.ProductId, rate.UserId, cancellationToken);
                if (existingRate != null)
                {
                    existingRate.Rating = rate.Rating;
                    ratesToUpdate.Add(existingRate);
                }
                else
                {
                    ratesToAdd.Add(rate);
                }
            }
            List<ProductRate> addedRates = new List<ProductRate>();
            if (ratesToAdd.Count > 0)
            {
                addedRates = await _productRateRepository.AddProductRatesAsync(ratesToAdd, cancellationToken);
            }
            List<ProductRate> updatedRates = new List<ProductRate>();
            if (ratesToUpdate.Count > 0)
            {
                updatedRates = await _productRateRepository.UpdateProductRatesAsync(ratesToUpdate, cancellationToken);
            }
            var allRates = addedRates.Concat(updatedRates).ToList();
            return ToProductRateResponseMapper.ToProductRateResponseList(allRates);
        }
        public async Task<bool> DeleteProductRateAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            return await _productRateRepository.DeleteProductRateAsync(productId, userId, cancellationToken);
        }
        public async Task<bool> DeleteProductRatesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productRateRepository.DeleteProductRatesByProductIdAsync(productId, cancellationToken);
        }
        public async Task<bool> DeleteProductRatesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _productRateRepository.DeleteProductRatesByUserIdAsync(userId, cancellationToken);
        }
        public async Task<int> GetRateCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productRateRepository.GetRateCountByProductIdAsync(productId, cancellationToken);
        }
        #endregion
        #region product-like Methods
        public async Task<ProductLikeResponse> GetProductLikeByProductIdAndUserIdAsync(
            bool isAdmin,
            long productId, long userId, CancellationToken cancellationToken = default)
        {
            var like = await _productLikeRepository.GetProductLikeByProductIdAndUserIdAsync(productId, userId, cancellationToken);
            if (like == null)
            {
                throw new AppValidationException("Product like not found", AppErrorCode.NOT_FOUND, 404);
            }
            return isAdmin ? ToProductLikeResponseMapper.ToAdminProductLikeResponse(like)
                : ToProductLikeResponseMapper.ToProductLikeResponse(like);
        }
        public async Task<PaginationResponse<ProductLikeResponse>> GetProductLikesByProductIdAsync(
            bool isAdmin,
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productLikeRepository.GetProductLikesByProductIdAsync(
                productId,
                sortBy,
                page,
                limit,
                cancellationToken);
            var items = isAdmin ?
                ToProductLikeResponseMapper.ToAdminProductLikeResponseList(result.Items) :
                ToProductLikeResponseMapper.ToProductLikeResponseList(result.Items);
            return new PaginationResponse<ProductLikeResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<ProductLikeResponse>> GetProductLikesByUserIdAsync(
            bool isAdmin,
            long userId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productLikeRepository.GetProductLikesByUserIdAsync(
                userId,
                sortBy,
                page,
                limit,
                cancellationToken);
            var items = isAdmin ?
                ToProductLikeResponseMapper.ToAdminProductLikeResponseList(result.Items) :
                ToProductLikeResponseMapper.ToProductLikeResponseList(result.Items);
            return new PaginationResponse<ProductLikeResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<PaginationResponse<ProductLikeResponse>> GetAllProductLikesAsync(
            bool isAdmin,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _productLikeRepository.GetAllProductLikesAsync(sortBy, page, limit, cancellationToken);
            var items = isAdmin ?
                ToProductLikeResponseMapper.ToAdminProductLikeResponseList(result.Items) :
                ToProductLikeResponseMapper.ToProductLikeResponseList(result.Items);
            return new PaginationResponse<ProductLikeResponse>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                Items = items
            };
        }
        public async Task<ProductLikeResponse> AddOrUpdateProductLikeAsync(ProductLike productLike, CancellationToken cancellationToken = default)
        {
            var existingLike = await _productLikeRepository.GetProductLikeByProductIdAndUserIdAsync(productLike.ProductId, productLike.UserId, cancellationToken);
            if (existingLike != null)
            {
                existingLike.Status = productLike.Status;
                var updated = await _productLikeRepository.UpdateProductLikeAsync(existingLike, cancellationToken);
                return ToProductLikeResponseMapper.ToProductLikeResponse(updated);
            }
            else
            {
                var added = await _productLikeRepository.AddProductLikeAsync(productLike, cancellationToken);
                return ToProductLikeResponseMapper.ToProductLikeResponse(added);
            }
        }
        public async Task<List<ProductLikeResponse>> AddOrUpdateProductLikesAsync(List<ProductLike> productLikes, CancellationToken cancellationToken = default)
        {
            List<ProductLike> likesToAdd = new List<ProductLike>();
            List<ProductLike> likesToUpdate = new List<ProductLike>();
            foreach (var like in productLikes)
            {
                var existingLike = await _productLikeRepository.GetProductLikeByProductIdAndUserIdAsync(like.ProductId, like.UserId, cancellationToken);
                if (existingLike != null)
                {
                    existingLike.Status = like.Status;
                    likesToUpdate.Add(existingLike);
                }
                else
                {
                    likesToAdd.Add(like);
                }
            }
            List<ProductLike> addedLikes = new List<ProductLike>();
            if (likesToAdd.Count > 0)
            {
                addedLikes = await _productLikeRepository.AddProductLikesAsync(likesToAdd, cancellationToken);
            }
            List<ProductLike> updatedLikes = new List<ProductLike>();
            if (likesToUpdate.Count > 0)
            {
                updatedLikes = await _productLikeRepository.UpdateProductLikesAsync(likesToUpdate, cancellationToken);
            }
            var allLikes = addedLikes.Concat(updatedLikes).ToList();
            return ToProductLikeResponseMapper.ToProductLikeResponseList(allLikes);
        }
        public async Task<bool> DeleteProductLikeAsync(long productId, long userId, CancellationToken cancellationToken = default)
        {
            return await _productLikeRepository.DeleteProductLikeAsync(productId, userId, cancellationToken);
        }
        public async Task<bool> DeleteProductLikesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _productLikeRepository.DeleteProductLikesByProductIdAsync(productId, cancellationToken);
        }
        public async Task<bool> DeleteProductLikesByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _productLikeRepository.DeleteProductLikesByUserIdAsync(userId, cancellationToken);
        }
        #endregion
    }
}



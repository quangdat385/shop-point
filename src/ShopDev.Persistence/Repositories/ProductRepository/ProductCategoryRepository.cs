namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;
    using Amazon.Runtime;

    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly AppDbContext _db;

        public ProductCategoryRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductCategory?> GetProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductCategories
                .Where(pc => pc.ProductId == productId && pc.CategoryId == categoryId)
                .Include(pc => pc.SdProduct)
                .Include(pc => pc.Category)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<ProductCategory>> GetCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductCategories
                .Where(pc => pc.ProductId == productId)
                .Include(pc => pc.SdProduct)
                .Include(pc => pc.Category)
                .OrderBy(pc => pc.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<SdProduct>> GetProductsByCategoryIdAsync(long categoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            byte product_status = 1,
            bool is_deleted = false,
            CancellationToken cancellationToken = default)
        {
            // Get category IDs first
            var categoryIds = await GetAllChildCategoryIdsAsync(categoryId, cancellationToken);

            // Build the base query with required includes
            var query = _db.ProductCategories
                .Where(pc => categoryIds.Contains(pc.CategoryId) &&
                            pc.SdProduct != null &&
                            pc.SdProduct.ProductStatus == product_status &&
                            pc.SdProduct.IsDeleted == is_deleted)
                .AsNoTracking();

            // Apply sorting
            if (sortBy != null)
            {
                IOrderedQueryable<ProductCategory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.SdProduct!.Id) : query.OrderByDescending(pc => pc.SdProduct!.Id))
                            : (ascending ? ordered.ThenBy(pc => pc.SdProduct!.Id) : ordered.ThenByDescending(pc => pc.SdProduct!.Id));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.SdProduct!.CreatedAt) : query.OrderByDescending(pc => pc.SdProduct!.CreatedAt))
                            : (ascending ? ordered.ThenBy(pc => pc.SdProduct!.CreatedAt) : ordered.ThenByDescending(pc => pc.SdProduct!.CreatedAt));
                        break;
                    case "SkuPrice":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.SdProduct!.ProductSkus.Min(s => s.Sku != null ? s.Sku.SkuPrice : 0))
                                       : query.OrderByDescending(pc => pc.SdProduct!.ProductSkus.Min(s => s.Sku != null ? s.Sku.SkuPrice : 0)))
                            : (ascending ? ordered.ThenBy(pc => pc.SdProduct!.ProductSkus.Min(s => s.Sku != null ? s.Sku.SkuPrice : 0))
                                        : ordered.ThenByDescending(pc => pc.SdProduct!.ProductSkus.Min(s => s.Sku != null ? s.Sku.SkuPrice : 0)));
                        break;
                    default:
                        break;
                }

                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(pc => pc.SdProduct!.Id);
            }

            // Count total before pagination
            var totalItems = await query.CountAsync(cancellationToken);

            // Paginate and load only necessary data
            var products = await query
                .Select(pc => pc.SdProduct)
                .Distinct()
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            //// Load products with their required relationships only
            //var items = await _db.ProductCategories
            //    .Where(pc => productIds.Contains(pc.SdProduct!.Id))
            //    .Select(pc => pc.SdProduct!)
            //    .Distinct()
            //    .Include(p => p.ProductMedias)
            //    .Include(p => p.ProductLocations)
            //        .ThenInclude(pl => pl.Location)
            //    .Include(p => p.ProductDiscounts)
            //        .ThenInclude(pd => pd.Discount)
            //    .Include(p => p.ProductSkus)
            //        .ThenInclude(ps => ps.Sku)
            //            .ThenInclude(sku => sku!.SkuInventories)
            //    .AsNoTracking()
            //    .ToListAsync(cancellationToken);

            return new PaginationResponse<SdProduct>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = (int)System.Math.Ceiling((double)totalItems / limit),
                Items = products!
            };
        }

        /// <summary>
        /// Gets all child category IDs recursively including the parent category itself
        /// </summary>
        private async Task<List<long>> GetAllChildCategoryIdsAsync(long categoryId, CancellationToken cancellationToken = default)
        {
            var categoryIds = new List<long> { categoryId };

            // Load the category with all its children (all levels)
            var category = await _db.Categories
                .Where(c => c.Id == categoryId)
                .Include(c => c.ChildCategories)
                    .ThenInclude(cc => cc.ChildCategories)
                    .ThenInclude(cc => cc.ChildCategories)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (category == null)
            {
                return categoryIds;
            }

            // Recursively collect all descendant IDs in-memory
            var descendantIds = GetAllDescendantIds(category);
            categoryIds.AddRange(descendantIds);

            return categoryIds.Distinct().ToList();
        }

        /// <summary>
        /// Helper method to recursively collect descendant category IDs (in-memory)
        /// </summary>
        private List<long> GetAllDescendantIds(Category category)
        {
            var ids = new List<long>();

            if (category.ChildCategories == null || category.ChildCategories.Count == 0)
            {
                return ids;
            }

            foreach (var child in category.ChildCategories)
            {
                ids.Add(child.Id);
                ids.AddRange(GetAllDescendantIds(child));
            }

            return ids;
        }

        public async Task<PaginationResponse<ProductCategory>> GetAllProductCategoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductCategories.AsNoTracking();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductCategory>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.ProductId) : query.OrderByDescending(pc => pc.ProductId))
                            : (ascending ? ordered.ThenBy(pc => pc.ProductId) : ordered.ThenByDescending(pc => pc.ProductId));
                        break;
                    case "CategoryId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.CategoryId) : query.OrderByDescending(pc => pc.CategoryId))
                            : (ascending ? ordered.ThenBy(pc => pc.CategoryId) : ordered.ThenByDescending(pc => pc.CategoryId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pc => pc.CreatedAt) : query.OrderByDescending(pc => pc.CreatedAt))
                            : (ascending ? ordered.ThenBy(pc => pc.CreatedAt) : ordered.ThenByDescending(pc => pc.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(pc => pc.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Include(pc => pc.SdProduct)
                .Include(pc => pc.Category)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductCategory>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<ProductCategory> AddProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default)
        {
            _db.ProductCategories.Add(productCategory);
            await _db.SaveChangesAsync(cancellationToken);
            return productCategory;
        }

        public async Task<List<ProductCategory>> AddProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default)
        {
            _db.ProductCategories.AddRange(productCategories);
            await _db.SaveChangesAsync(cancellationToken);
            return productCategories;
        }

        public async Task<List<ProductCategory>> UpdateProductCategoriesAsync(List<ProductCategory> productCategories, CancellationToken cancellationToken = default)
        {
            foreach (var pc in productCategories)
            {
                var existingPc = await _db.ProductCategories
                    .FirstOrDefaultAsync(e => e.ProductId == pc.ProductId && e.CategoryId == pc.CategoryId, cancellationToken);

                if (existingPc != null)
                {
                    existingPc.UpdatedAt = pc.UpdatedAt;
                    _db.ProductCategories.Update(existingPc);
                }
                else
                {
                    _db.ProductCategories.Add(pc);
                }
            }
            await _db.SaveChangesAsync(cancellationToken);
            return productCategories;
        }

        public async Task<ProductCategory> UpdateProductCategoryAsync(ProductCategory productCategory, CancellationToken cancellationToken = default)
        {
            _db.ProductCategories.Update(productCategory);
            await _db.SaveChangesAsync(cancellationToken);
            return productCategory;
        }

        public async Task<bool> DeleteProductCategoryAsync(long productId, long categoryId, CancellationToken cancellationToken = default)
        {
            var productCategory = await _db.ProductCategories
                .FirstOrDefaultAsync(pc => pc.ProductId == productId && pc.CategoryId == categoryId, cancellationToken);

            if (productCategory == null)
            {
                return false;
            }

            _db.ProductCategories.Remove(productCategory);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteProductCategoriesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productCategories = await _db.ProductCategories
                .Where(pc => pc.ProductId == productId)
                .ToListAsync(cancellationToken);

            if (productCategories.Count == 0)
            {
                return false;
            }

            _db.ProductCategories.RemoveRange(productCategories);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteProductCategoriesByCategoryIdAsync(long categoryId, CancellationToken cancellationToken = default)
        {
            var productCategories = await _db.ProductCategories
                .Where(pc => pc.CategoryId == categoryId)
                .ToListAsync(cancellationToken);

            if (productCategories.Count == 0)
            {
                return false;
            }

            _db.ProductCategories.RemoveRange(productCategories);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<int> GetCategoryCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductCategories
                .Where(pc => pc.ProductId == productId)
                .CountAsync(cancellationToken);
        }
    }
}

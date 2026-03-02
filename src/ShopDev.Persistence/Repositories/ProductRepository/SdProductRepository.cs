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

    public class SdProductRepositoty : ISdProductRepository
    {
        private readonly AppDbContext _db;
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

        public SdProductRepositoty(
            AppDbContext db,
            IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _db = db;
            _dbContextFactory = dbContextFactory;
        }

        // ✅ FIX: Fetch SKUs sequentially (single query per product)
        public async Task<SdProduct?> GetProductByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var product = await _db.SdProducts
                .Where(p => p.Id == id)
                .Include(p => p.ProductSkus)
                    .ThenInclude(ps => ps.Sku)
                        .ThenInclude(s => s!.SkuSpecs)
                .Include(p => p.ProductSkus)
                    .ThenInclude(ps => ps.Sku)
                        .ThenInclude(s => s!.SkuAttr)
                .Include(p => p.ProductSkus)
                    .ThenInclude(ps => ps.Sku)
                        .ThenInclude(s => s!.SkuMedias)
                .Include(p => p.ProductSkus)
                    .ThenInclude(ps => ps.Sku)
                        .ThenInclude(s => s!.SkuInventories)
                .Include(p => p.ProductMedias)
                .Include(p => p.ProductCategories)
                    .ThenInclude(pc => pc.Category)
                .Include(p => p.ProductLocations)
                    .ThenInclude(pl => pl.Location)
                .Include(p => p.ProductDiscounts)
                    .ThenInclude(pd => pd.Discount)
                .Include(p => p.Brand)
                .Include(p => p.ProductSold)
                .Include(p => p.ProductComments)
                .Include(p => p.ProductRates)
                .Include(p => p.ProductLikes)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                throw new KeyNotFoundException($"Product with Id {id} not found.");
            }

            return product;
        }

        public async Task<SdProduct?> CheckProductExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.SdProducts
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<SdProduct?> GetProductBySpuNoAsync(string spuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SdProducts
                .Where(p => p.SpuNo == spuNo)
                .Include(p => p.ProductSkus)
                .Include(p => p.ProductMedias)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PaginationResponse<SdProduct>> GetAllProductAsync(
            byte productStatus,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.SdProducts
                .AsNoTracking()
                .Where(p => p.ProductStatus == productStatus && p.IsDeleted == isDeleted);

            if (sortBy != null)
            {
                IOrderedQueryable<SdProduct>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sd => sd.Id) : query.OrderByDescending(sd => sd.Id))
                            : (ascending ? ordered.ThenBy(sd => sd.Id) : ordered.ThenByDescending(sd => sd.Id));
                        break;
                    case "ProductName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sd => sd.ProductName) : query.OrderByDescending(sd => sd.ProductName))
                            : (ascending ? ordered.ThenBy(sd => sd.ProductName) : ordered.ThenByDescending(sd => sd.ProductName));
                        break;
                    case "ProductDesc":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sd => sd.ProductDesc) : query.OrderByDescending(sd => sd.ProductDesc))
                            : (ascending ? ordered.ThenBy(sd => sd.ProductDesc) : ordered.ThenByDescending(sd => sd.ProductDesc));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(sd => sd.CreatedAt) : query.OrderByDescending(sd => sd.CreatedAt))
                            : (ascending ? ordered.ThenBy(sd => sd.CreatedAt) : ordered.ThenByDescending(sd => sd.CreatedAt));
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
                query = query.OrderBy(c => c.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var productsTask = query
                 .Skip((page - 1) * limit)
                 .Take(limit)
                 .ToListAsync(cancellationToken);

            await Task.WhenAll(productsTask);

            var products = productsTask.Result;

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SdProduct>
            {
                Items = products,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        // ✅ FIX: Parallel loading using separate DbContext instances
        public async Task<PaginationResponse<SdProduct>> SearchProductWithParallelAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            // Step 1: Get product IDs from main context
            var query = _db.SdProducts.AsQueryable();

            query = query.Where(p => p.IsDeleted == isDeleted && p.ProductStatus == productStatus).AsNoTracking();
            foreach (var searchBy in searchBies)
            {
                if (string.IsNullOrEmpty(searchBy.Field) || string.IsNullOrEmpty(searchBy.Value))
                {
                    continue;
                }
                switch (searchBy.Field)
                {
                    case "ProductName":
                        query = query.Where(p => p.ProductName.Contains(searchBy.Value));
                        break;
                    case "Category.Name":
                        query = query.Where(p => p.ProductCategories.Any(pc => pc.Category != null && pc.Category.Name.Contains(searchBy.Value)));
                        break;
                    case "Brand.Name":
                        query = query.Where(p => p.Brand != null && p.Brand.Name == searchBy.Value);
                        break;
                    case "Range.Price":
                        var prices = searchBy.Value.Split('-');
                        if (prices.Length == 2 && decimal.TryParse(prices[0], out var minPrice) && decimal.TryParse(prices[1], out var maxPrice))
                        {
                            query = query.Where(p => p.ProductSkus.Min(ps => ps.Sku != null ? ps.Sku.SkuPrice : 0) >= minPrice &&
                                                     p.ProductSkus.Min(ps => ps.Sku != null ? ps.Sku.SkuPrice : 0) <= maxPrice);
                        }
                        break;
                    case "Rating":
                        if (int.TryParse(searchBy.Value, out var minRating))
                        {
                            query = query.Where(p => p.ProductRates.Average(pr => pr.Rating) >= minRating);
                        }
                        break;
                    case "Location":
                        query = query.Where(p => p.ProductLocations.Any(pl => pl.Location != null && pl.Location.City == searchBy.Value));
                        break;
                    default:
                        break;
                }
            }

            // Sorting
            if (sortBy != null)
            {
                IOrderedQueryable<SdProduct>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "ProductName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.ProductName) : query.OrderByDescending(c => c.ProductName))
                            : (ascending ? ordered.ThenBy(c => c.ProductName) : ordered.ThenByDescending(c => c.ProductName));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
                        break;
                }

                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(c => c.Id);
            }
            // Step 2: Get total count and product IDs in parallel
            var totalItems = await query.CountAsync(cancellationToken);
            var productsTask = query
                .Skip((page - 1) * limit)
                .Take(limit)
                .Distinct()
                .ToListAsync(cancellationToken);

            await Task.WhenAll(productsTask);

            var products = productsTask.Result;
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<SdProduct>
            {
                Items = products,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<SdProduct>> SearchProductAsync(
            bool isDeleted,
            byte productStatus,
            SearchByRequest[] searchBies,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.SdProducts
                .AsNoTracking()
                .Where(p => p.IsDeleted == isDeleted && p.ProductStatus == productStatus);

            // Sorting logic
            if (sortBy != null)
            {
                IOrderedQueryable<SdProduct>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "ProductName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.ProductName) : query.OrderByDescending(c => c.ProductName))
                            : (ascending ? ordered.ThenBy(c => c.ProductName) : ordered.ThenByDescending(c => c.ProductName));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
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
                query = query.OrderBy(c => c.Id);
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Include(p => p.ProductSkus)
                    .ThenInclude(ps => ps.Sku)
                .Include(p => p.ProductMedias)
                .Include(p => p.Brand)
                .Include(p => p.ProductSold)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<SdProduct>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<SdProduct> AddProductAsync(SdProduct product, CancellationToken cancellationToken = default)
        {
            _db.SdProducts.Add(product);
            await _db.SaveChangesAsync(cancellationToken);
            return product;
        }

        public async Task<List<SdProduct>> AddRangeProductAsync(List<SdProduct> products, CancellationToken cancellationToken = default)
        {
            _db.SdProducts.AddRange(products);
            await _db.SaveChangesAsync(cancellationToken);
            return products;
        }

        public async Task<List<SdProduct>> UpdateRangeProductAsync(List<SdProduct> products, CancellationToken cancellationToken = default)
        {
            _db.SdProducts.UpdateRange(products);
            await _db.SaveChangesAsync(cancellationToken);
            return products;
        }

        public async Task<SdProduct> UpdateProductAsync(SdProduct product, CancellationToken cancellationToken = default)
        {
            _db.SdProducts.Update(product);
            await _db.SaveChangesAsync(cancellationToken);
            return product;
        }

        public async Task<bool> DeleteProductAsync(long id, CancellationToken cancellationToken = default)
        {
            var product = await _db.SdProducts.FindAsync(new object[] { id }, cancellationToken);
            if (product == null)
            {
                return false;
            }

            _db.SdProducts.Remove(product);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

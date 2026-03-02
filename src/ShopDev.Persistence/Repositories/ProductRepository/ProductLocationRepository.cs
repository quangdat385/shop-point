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
    using Amazon.SimpleEmail.Model;

    public class ProductLocationRepository : IProductLocationRepository
    {
        private readonly AppDbContext _db;

        public ProductLocationRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductLocation?> GetProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductLocations
                .Where(pl => pl.ProductId == productId && pl.LocationId == locationId)
                .Include(pl => pl.SdProduct)
                .Include(pl => pl.Location)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<ProductLocation>> GetLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductLocations
                .Where(pl => pl.ProductId == productId)
                .Include(pl => pl.SdProduct)
                .Include(pl => pl.Location)
                .OrderBy(pl => pl.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductLocation>> GetProductsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductLocations
                .Where(pl => pl.LocationId == locationId)
                .Include(pl => pl.SdProduct)
                .Include(pl => pl.Location)
                .OrderBy(pl => pl.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<ProductLocation>> GetAllProductLocationsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductLocations.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductLocation>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pl => pl.ProductId) : query.OrderByDescending(pl => pl.ProductId))
                            : (ascending ? ordered.ThenBy(pl => pl.ProductId) : ordered.ThenByDescending(pl => pl.ProductId));
                        break;
                    case "LocationId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pl => pl.LocationId) : query.OrderByDescending(pl => pl.LocationId))
                            : (ascending ? ordered.ThenBy(pl => pl.LocationId) : ordered.ThenByDescending(pl => pl.LocationId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(pl => pl.CreatedAt) : query.OrderByDescending(pl => pl.CreatedAt))
                            : (ascending ? ordered.ThenBy(pl => pl.CreatedAt) : ordered.ThenByDescending(pl => pl.CreatedAt));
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
                query = query.OrderBy(pl => pl.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(pl => pl.SdProduct)
                .Include(pl => pl.Location)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductLocation>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<ProductLocation> AddProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default)
        {
            productLocation.CreatedAt = DateTime.UtcNow;
            productLocation.UpdatedAt = DateTime.UtcNow;

            _db.ProductLocations.Add(productLocation);
            await _db.SaveChangesAsync(cancellationToken);

            return productLocation;
        }

        public async Task<List<ProductLocation>> AddProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default)
        {
            _db.ProductLocations.AddRange(productLocations);
            await _db.SaveChangesAsync(cancellationToken);
            return productLocations;
        }

        public async Task<List<ProductLocation>> UpdateProductLocationsAsync(List<ProductLocation> productLocations, CancellationToken cancellationToken = default)
        {
            _db.ProductLocations.UpdateRange(productLocations);
            await _db.SaveChangesAsync(cancellationToken);
            return productLocations;
        }

        public async Task<ProductLocation> UpdateProductLocationAsync(ProductLocation productLocation, CancellationToken cancellationToken = default)
        {
            productLocation.UpdatedAt = DateTime.UtcNow;

            _db.ProductLocations.Update(productLocation);
            await _db.SaveChangesAsync(cancellationToken);

            return productLocation;
        }

        public async Task<bool> DeleteProductLocationAsync(long productId, long locationId, CancellationToken cancellationToken = default)
        {
            var productLocation = await _db.ProductLocations
                .FirstOrDefaultAsync(pl => pl.ProductId == productId && pl.LocationId == locationId, cancellationToken);
            
            if (productLocation == null)
            {
                return false;
            }

            _db.ProductLocations.Remove(productLocation);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductLocationsByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var productLocations = await _db.ProductLocations
                .Where(pl => pl.ProductId == productId)
                .ToListAsync(cancellationToken);
            
            if (productLocations.Count == 0)
            {
                return false;
            }

            _db.ProductLocations.RemoveRange(productLocations);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteProductLocationsByLocationIdAsync(long locationId, CancellationToken cancellationToken = default)
        {
            var productLocations = await _db.ProductLocations
                .Where(pl => pl.LocationId == locationId)
                .ToListAsync(cancellationToken);
            
            if (productLocations.Count == 0)
            {
                return false;
            }

            _db.ProductLocations.RemoveRange(productLocations);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetLocationCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductLocations
                .Where(pl => pl.ProductId == productId)
                .CountAsync(cancellationToken);
        }
    }
}

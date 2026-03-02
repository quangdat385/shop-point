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

    public class ProductMediaRepository : IProductMediaRepository
    {
        private readonly AppDbContext _db;

        public ProductMediaRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ProductMedia?> GetMediaByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task<List<ProductMedia>> GetMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .Where(m => m.ProductId == productId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductMedia>> GetImagesByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .Where(m => m.ProductId == productId && m.MediaType == "image")
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ProductMedia>> GetVideosByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .Where(m => m.ProductId == productId && m.MediaType == "video")
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<ProductMedia>> GetAllProductMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductMedias.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductMedia>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.Id) : query.OrderByDescending(m => m.Id))
                            : (ascending ? ordered.ThenBy(m => m.Id) : ordered.ThenByDescending(m => m.Id));
                        break;
                    case "ProductId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.ProductId) : query.OrderByDescending(m => m.ProductId))
                            : (ascending ? ordered.ThenBy(m => m.ProductId) : ordered.ThenByDescending(m => m.ProductId));
                        break;
                    case "MediaType":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.MediaType) : query.OrderByDescending(m => m.MediaType))
                            : (ascending ? ordered.ThenBy(m => m.MediaType) : ordered.ThenByDescending(m => m.MediaType));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.CreatedAt) : query.OrderByDescending(m => m.CreatedAt))
                            : (ascending ? ordered.ThenBy(m => m.CreatedAt) : ordered.ThenByDescending(m => m.CreatedAt));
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
                query = query.OrderBy(m => m.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductMedia>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<ProductMedia>> GetMediaByProductIdPaginatedAsync(long productId, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.ProductMedias.Where(m => m.ProductId == productId).AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<ProductMedia>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.Id) : query.OrderByDescending(m => m.Id))
                            : (ascending ? ordered.ThenBy(m => m.Id) : ordered.ThenByDescending(m => m.Id));
                        break;
                    case "MediaType":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.MediaType) : query.OrderByDescending(m => m.MediaType))
                            : (ascending ? ordered.ThenBy(m => m.MediaType) : ordered.ThenByDescending(m => m.MediaType));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.CreatedAt) : query.OrderByDescending(m => m.CreatedAt))
                            : (ascending ? ordered.ThenBy(m => m.CreatedAt) : ordered.ThenByDescending(m => m.CreatedAt));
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
                query = query.OrderBy(m => m.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<ProductMedia>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<ProductMedia> AddMediaAsync(ProductMedia media, CancellationToken cancellationToken = default)
        {
            _db.ProductMedias.Add(media);
            await _db.SaveChangesAsync(cancellationToken);

            return media;
        }
        public async Task<List<ProductMedia>> AddMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default)
        {
            _db.ProductMedias.AddRange(mediaList);
            await _db.SaveChangesAsync(cancellationToken);
            return mediaList;
        }
        public async Task<List<ProductMedia>> UpdateMediaRangeAsync(List<ProductMedia> mediaList, CancellationToken cancellationToken = default)
        {
            _db.ProductMedias.UpdateRange(mediaList);
            await _db.SaveChangesAsync(cancellationToken);
            return mediaList;
        }

        public async Task<ProductMedia> UpdateMediaAsync(ProductMedia media, CancellationToken cancellationToken = default)
        {
            _db.ProductMedias.Update(media);
            await _db.SaveChangesAsync(cancellationToken);

            return media;
        }

        public async Task<bool> DeleteMediaAsync(long id, CancellationToken cancellationToken = default)
        {
            var media = await _db.ProductMedias.FindAsync(new object[] { id }, cancellationToken);
            if (media == null)
            {
                return false;
            }

            _db.ProductMedias.Remove(media);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteMediaByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            var medias = await _db.ProductMedias
                .Where(m => m.ProductId == productId)
                .ToListAsync(cancellationToken);
            
            if (medias.Count == 0)
            {
                return false;
            }

            _db.ProductMedias.RemoveRange(medias);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetMediaCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .Where(m => m.ProductId == productId)
                .CountAsync(cancellationToken);
        }

        public async Task<int> GetImageCountByProductIdAsync(long productId, CancellationToken cancellationToken = default)
        {
            return await _db.ProductMedias
                .Where(m => m.ProductId == productId && m.MediaType == "image")
                .CountAsync(cancellationToken);
        }
    }
}

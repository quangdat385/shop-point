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

    public class SkuMediaRepository : ISkuMediaRepository
    {
        private readonly AppDbContext _db;

        public SkuMediaRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<SkuMedia?> GetMediaByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task<List<SkuMedia>> GetMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SkuMedia>> GetImagesBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo && m.MediaType == "image")
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SkuMedia>> GetVideosBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo && m.MediaType == "video")
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<PaginationResponse<SkuMedia>> GetAllMediaAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuMedias.AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuMedia>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.Id) : query.OrderByDescending(m => m.Id))
                            : (ascending ? ordered.ThenBy(m => m.Id) : ordered.ThenByDescending(m => m.Id));
                        break;
                    case "SkuNo":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(m => m.SkuNo) : query.OrderByDescending(m => m.SkuNo))
                            : (ascending ? ordered.ThenBy(m => m.SkuNo) : ordered.ThenByDescending(m => m.SkuNo));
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

            return new PaginationResponse<SkuMedia>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<SkuMedia>> GetMediaBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.SkuMedias.Where(m => m.SkuNo == skuNo).AsQueryable();

            if (sortBy != null)
            {
                IOrderedQueryable<SkuMedia>? ordered = null;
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

            return new PaginationResponse<SkuMedia>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<SkuMedia> AddMediaAsync(SkuMedia media, CancellationToken cancellationToken = default)
        {
            _db.SkuMedias.Add(media);
            await _db.SaveChangesAsync(cancellationToken);

            return media;
        }
        public async Task<List<SkuMedia>> AddMediaRangeAsync(List<SkuMedia> mediaList, CancellationToken cancellationToken = default)
        {
            _db.SkuMedias.AddRange(mediaList);
            await _db.SaveChangesAsync(cancellationToken);
            return mediaList;
        }

        public async Task<List<SkuMedia>> UpdateMediaRangeAsycn(List<SkuMedia> mediaList, CancellationToken cancellationToken = default)
        {
            foreach (var media in mediaList)
            {
                _db.SkuMedias.Update(media);
            }
            await _db.SaveChangesAsync(cancellationToken);
            return mediaList;
        }

        public async Task<SkuMedia> UpdateMediaAsync(SkuMedia media, CancellationToken cancellationToken = default)
        {
            _db.SkuMedias.Update(media);
            await _db.SaveChangesAsync(cancellationToken);

            return media;
        }

        public async Task<bool> DeleteMediaAsync(long id, CancellationToken cancellationToken = default)
        {
            var media = await _db.SkuMedias.FindAsync(new object[] { id }, cancellationToken);
            if (media == null)
            {
                return false;
            }

            _db.SkuMedias.Remove(media);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteMediaBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            var medias = await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo)
                .ToListAsync(cancellationToken);
            
            if (medias.Count == 0)
            {
                return false;
            }

            _db.SkuMedias.RemoveRange(medias);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<int> GetMediaCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo)
                .CountAsync(cancellationToken);
        }

        public async Task<int> GetImageCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default)
        {
            return await _db.SkuMedias
                .Where(m => m.SkuNo == skuNo && m.MediaType == "image")
                .CountAsync(cancellationToken);
        }
    }
}

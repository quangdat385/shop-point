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
    public class BrandRepository : IBrandRepository
    {
        private readonly AppDbContext _db;
        public BrandRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Brand?> GetBrandByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Brands
               .Where(b => b.Id == id)
               .Include(b => b.Products)
               .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Brand?> CheckBrandExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Brands
               .Where(b => b.Id == id)
               .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Brand>> GetAllBrandsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Brands.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<Brand>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(b => b.Id) : query.OrderByDescending(b => b.Id))
                            : (ascending ? ordered.ThenBy(b => b.Id) : ordered.ThenByDescending(b => b.Id));
                        break;
                    case "Name":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(b => b.Name) : query.OrderByDescending(b => b.Name))
                            : (ascending ? ordered.ThenBy(b => b.Name) : ordered.ThenByDescending(b => b.Name));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(b => b.CreatedAt) : query.OrderByDescending(b => b.CreatedAt))
                            : (ascending ? ordered.ThenBy(b => b.CreatedAt) : ordered.ThenByDescending(b => b.CreatedAt));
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
                query = query.OrderBy(b => b.Id);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Brand>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Brand> AddBrandAsync(Brand brand, CancellationToken cancellationToken = default)
        {
            _db.Brands.Add(brand);
            await _db.SaveChangesAsync(cancellationToken);
            return brand;
        }
        public async Task<List<Brand>> AddBrandsAsync(List<Brand> brands, CancellationToken cancellationToken = default)
        {
            _db.Brands.AddRange(brands);
            await _db.SaveChangesAsync(cancellationToken);
            return brands;
        }
        public async Task<Brand> UpdateBrandAsync(Brand brand, CancellationToken cancellationToken = default)
        {
            _db.Brands.Update(brand);
            await _db.SaveChangesAsync(cancellationToken);
            return brand;
        }
        public async Task<List<Brand>> UpdateBrandsAsync(List<Brand> brands, CancellationToken cancellationToken = default)
        {
            _db.Brands.UpdateRange(brands);
            await _db.SaveChangesAsync(cancellationToken);
            return brands;
        }
        public async Task<bool> DeleteBrandAsync(long id, CancellationToken cancellationToken = default)
        {
            var existBrand = await _db.Brands.Where(b => b.Id == id).FirstOrDefaultAsync(cancellationToken);
            if (existBrand == null)
            {
                return false;
            }
            _db.Brands.Remove(existBrand);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}


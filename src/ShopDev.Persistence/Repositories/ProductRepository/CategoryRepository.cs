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

    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _db;

        public CategoryRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Category?> GetCategoryByIdAsync(long id, bool isActive, CancellationToken cancellationToken = default)
        {
            return await _db.Categories
               .Where(c => c.Id == id && c.IsActive == isActive)
               .Include(c => c.ChildCategories)
                    .ThenInclude(cc => cc.ChildCategories)
               .Include(c => c.ProductCategories)
                    .ThenInclude(pc => pc.SdProduct)
               .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Category?> CheckCategoryExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Categories
               .Where(c => c.Id == id)
               .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<PaginationResponse<Category>> GetAllCategoriesAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Categories.AsQueryable();
            query = query.Where(c => c.IsActive && c.ParentId == null);
            if (sortBy != null)
            {
                IOrderedQueryable<Category>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;

                    case "Name":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name))
                            : (ascending ? ordered.ThenBy(c => c.Name) : ordered.ThenByDescending(c => c.Name));
                        break;

                    case "Description":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Description) : query.OrderByDescending(c => c.Description))
                            : (ascending ? ordered.ThenBy(c => c.Description) : ordered.ThenByDescending(c => c.Description));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
                        break;

                    default:
                        // Unknown field: no-op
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

            var items = await query
                .Include(c => c.ChildCategories)
                    .ThenInclude(cc => cc.ChildCategories)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = limit > 0 ? (int)Math.Ceiling((double)totalItems / limit) : 1;
            return new PaginationResponse<Category>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
        public async Task<Category> AddCategoryAsync(Category category, CancellationToken cancellationToken = default)
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            return category;
        }
        public async Task<List<Category>> AddCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default)
        {
            _db.Categories.AddRange(categories);
            await _db.SaveChangesAsync();
            return categories;
        }
        public async Task<Category> UpdateCategoryAsync(Category category, long id, CancellationToken cancellationToken = default)
        {
            _db.Categories.Update(category);
            await _db.SaveChangesAsync();
            return category;
        }
        public async Task<List<Category>> UpdateCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default)
        {
            _db.Categories.UpdateRange(categories);
            await _db.SaveChangesAsync();
            return categories;
        }
        public async Task<bool> DeleteCategoryAsync(long id, CancellationToken cancellationToken = default)
        {
            Category? cate = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (cate == null)
            {
                return false;
            }
            _db.Categories.Remove(cate);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}


namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface ICategoryRepository
    {
        Task<Category?> GetCategoryByIdAsync(long id,bool isActive, CancellationToken cancellationToken = default);
        Task<Category?> CheckCategoryExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Category>> GetAllCategoriesAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Category> AddCategoryAsync(Category category, CancellationToken cancellationToken = default);
        Task<List<Category>> AddCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default);
        Task<Category> UpdateCategoryAsync(Category category, long id, CancellationToken cancellationToken = default);
        Task<List<Category>> UpdateCategoriesAsync(List<Category> categories, CancellationToken cancellationToken = default);
        Task<bool> DeleteCategoryAsync(long id, CancellationToken cancellationToken = default);
    }
}

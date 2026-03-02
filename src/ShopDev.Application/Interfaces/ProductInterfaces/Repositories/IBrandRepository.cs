namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IBrandRepository
    {
        Task<Brand?> GetBrandByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Brand?> CheckBrandExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Brand>> GetAllBrandsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Brand> AddBrandAsync(Brand brand, CancellationToken cancellationToken = default);
        Task<List<Brand>> AddBrandsAsync(List<Brand> brands, CancellationToken cancellationToken = default);
        Task<Brand> UpdateBrandAsync(Brand brand,CancellationToken cancellationToken = default);
        Task<List<Brand>> UpdateBrandsAsync(List<Brand> brands, CancellationToken cancellationToken = default);
        Task<bool> DeleteBrandAsync(long id, CancellationToken cancellationToken = default);
    }
}

namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISkuSpecRepository
    {
        Task<SkuSpec?> GetSpecByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<SkuSpec>> GetSpecsBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<SkuSpec?> GetSpecBySkuNoAndNameAsync(string skuNo, string specName, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuSpec>> GetAllSpecsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuSpec>> GetSpecsBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuSpec> AddSpecAsync(SkuSpec skuSpec, CancellationToken cancellationToken = default);
        Task<List<SkuSpec>> AddManySpecsAsync(List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default);
        Task<SkuSpec> UpdateSpecAsync(SkuSpec skuSpec, CancellationToken cancellationToken = default);
        Task<List<SkuSpec>> UpdateManySpecAsync(List<SkuSpec> skuSpecs, CancellationToken cancellationToken = default);
        Task<bool> DeleteSpecAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteSpecsBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetSpecCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuSpec>> SearchSpecByNameAsync(string specName, int page = 1, int limit = 10, CancellationToken cancellationToken = default);
    }
}

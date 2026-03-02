namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISkuRepository
    {
        Task<Sku?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Sku?> GetBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<Sku?> CheckSkuNoExistAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<Sku?> CheckSkuExistAsync(long id, CancellationToken cancellationToken = default);
        Task<Sku?> CheckSkuExistBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Sku>> GetAllSkusAsync(byte? status, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Sku> AddSkuAsync(Sku sku, CancellationToken cancellationToken = default);
        Task<List<Sku>> AddSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default);
        Task<Sku> UpdateSkuAsync(Sku sku, CancellationToken cancellationToken = default);
        Task<List<Sku>> UpdateSkusAsync(List<Sku> skus, CancellationToken cancellationToken = default);
        Task<bool> DeleteSkuAsync(long id, CancellationToken cancellationToken = default);
        Task<List<Sku>> SearchBySkuNameAsync(string skuName, int page, int limit, CancellationToken cancellationToken = default);
        Task<List<Sku>> GetSkusByProductIdAsync(long productId, CancellationToken cancellationToken = default);
    }
}

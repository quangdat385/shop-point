namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISkuAttrRepository
    {
        Task<SkuAttr?> GetAttrByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<SkuAttr?> GetAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuAttr>> GetAllAttrsAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuAttr> AddAttrAsync(SkuAttr skuAttr, CancellationToken cancellationToken = default);
        Task<SkuAttr> UpdateAttrAsync(SkuAttr skuAttr, CancellationToken cancellationToken = default);
        Task<bool> DeleteAttrAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<bool> ExistsAttrBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
    }
}

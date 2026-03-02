namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ISkuInventoryRepository
    {
        Task<SkuInventory?> GetInventoryByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<SkuInventory?> GetInventoryBySkuNoAndLocationAsync(string skuNo, long locationId, CancellationToken cancellationToken = default);
        Task<List<SkuInventory>> GetInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<List<SkuInventory>> GetInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuInventory>> GetAllInventoriesAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<SkuInventory>> GetInventoryBySkuNoPaginatedAsync(string skuNo, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<SkuInventory> AddInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default);
        Task<SkuInventory> UpdateInventoryAsync(SkuInventory inventory, CancellationToken cancellationToken = default);
        Task<bool> DeleteInventoryAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteInventoryBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<bool> DeleteInventoryByLocationIdAsync(long locationId, CancellationToken cancellationToken = default);
        Task<int> GetTotalStockBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<int> GetInventoryCountBySkuNoAsync(string skuNo, CancellationToken cancellationToken = default);
        Task<bool> UpdateStockAsync(string skuNo, long locationId, int quantityChange, CancellationToken cancellationToken = default);
    }
}

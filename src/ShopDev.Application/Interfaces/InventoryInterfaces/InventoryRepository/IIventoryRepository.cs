namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Application.Exceptions;
    using ShopDev.Domain.Entities;
    using System;
    using ShopDev.Application.Utils;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Shared;
    using ShopDev.Application.Mapper;
    using System.Linq;
    public interface IInventoryRepository
    {
        Task<Inventory?> GetInventoryByProductSkuShopAsync(long productId, long skuId, long shopId, CancellationToken cancellationToken = default);
        Task<Inventory?> GetInventoryByIdAsync(long inventoryId, CancellationToken cancellationToken = default);
        Task<Inventory?> CheckInventoryExist(long inventoryId, CancellationToken cancellationToken = default);
        Task<Inventory?> GetInventoryBySkuId(long skuId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Inventory>> GetInventoriesByShopIdAsync(
            long shopId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Inventory>> GetInventoriesByStoreIdAsync(
            long storeId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Inventory>> GetInventoriesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<Inventory> CreateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default);
        Task<Inventory> UpdateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default);
        Task<bool> DeleteInventoryAsync(long inventoryId, CancellationToken cancellationToken = default);
    }
}

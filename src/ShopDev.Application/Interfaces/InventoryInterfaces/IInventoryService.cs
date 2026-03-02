namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IInventoryService
    {
        // inventory methods
        Task<InventoryResponse> GetInventoryByProductSkuShopAsync(
            bool isAdmin,
            long productId,
            long skuId, long shopId, CancellationToken cancellationToken = default);
        Task<InventoryResponse> GetInventoryByIdAsync(long inventoryId, CancellationToken cancellationToken = default);
        Task<InventoryResponse> CheckInventoryExist(
            long inventoryId,
            CancellationToken cancellationToken = default);
        Task<InventoryResponse> GetInventoryBySkuId(
            long skuId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<InventoryResponse>> GetInventoriesByShopIdAsync(
            long shopId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<InventoryResponse>> GetInventoriesByStoreIdAsync(
            long storeId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<InventoryResponse>> GetInventoriesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<InventoryResponse> CreateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default);
        Task<InventoryResponse> UpdateInventoryAsync(Inventory inventory, CancellationToken cancellationToken = default);
        Task<bool> DeleteInventoryAsync(long inventoryId, CancellationToken cancellationToken = default);
        // Inventory Reservation methods
        //Task<InvenReservationResponse> GetInvenReservationByIdAsync(long invenReservationId, CancellationToken cancellationToken = default);
        //Task<InvenReservationResponse> CheckInvenReservationExist(long invenReservationId, CancellationToken cancellationToken = default);
        //Task<InvenReservationResponse> GetInvenReservationByCartIdAsync(long cartId, CancellationToken cancellationToken = default);
        //Task<PaginationResponse<InvenReservationResponse>> GetInvenReservationsByInventoryIdAsync(
        //    long inventoryId,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<InvenReservationResponse>> GetAllInvenReservationAsync(
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<InvenReservationResponse> CreateInvenReservationAsync(InvenReservation invenReservation, CancellationToken cancellationToken = default);
        //Task<InvenReservationResponse> UpdateInvenReservationAsync(InvenReservation invenReservation, CancellationToken cancellationToken = default);
        //Task<bool> DeleteInvenReservationAsync(long invenReservationId, CancellationToken cancellationToken = default);
    }
}

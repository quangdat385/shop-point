namespace ShopDev.Application.Interfaces
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    public interface IShopService
    {
        // shop endpoints
        Task<ShopResponse> GetShopByIdAsync(
            bool isAdmin,
            long id,
            int status,
            bool isDeleted,
            CancellationToken cancellationToken = default);
        Task<ShopResponse> CheckShopExistAsync(long id, CancellationToken cancellationToken = default);
        Task<ShopResponse> ShopNameExistsAsync(
            bool isAdmin,
            string shopName, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ShopResponse>> GetAllShopsAsync(
            bool isAdmin,
            int status,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<ShopResponse> AddShopAsync(Shop shop, CancellationToken cancellationToken = default);
        Task<List<ShopResponse>> AddShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default);
        Task<ShopResponse> UpdateShopAsync(bool isAdmin, Shop shop, CancellationToken cancellationToken = default);
        Task<List<ShopResponse>> UpdateShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteShopAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteShopAsync(long id, CancellationToken cancellationToken = default);

        // Shop Manager endpoints could be added here in the future

        Task<ShopManagerResponse> GetShopManagerByIdAsync(
            bool isAdmin,
            long id, CancellationToken cancellationToken = default);
        Task<ShopManagerResponse> CheckShopManagerExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ShopManagerResponse>> GetAllShopManagersAsync(
            bool isAdmin,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ShopManagerResponse> AddShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default);
        Task<List<ShopManagerResponse>> AddShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default);
        Task<ShopManagerResponse> UpdateShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default);
        Task<List<ShopManagerResponse>> UpdateShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default);
        Task<bool> DeleteShopManagerAsync(long id, CancellationToken cancellationToken = default);
        // Store endpoints could be added here in the future

        Task<StoreResponse> GetStoreByIdAsync(
            bool isAdmin,
            long id, int Status, bool isDeleted, CancellationToken cancellationToken = default);
        Task<StoreResponse> CheckStoreExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<StoreResponse>> GetAllStoresAsync(
            bool isAdmin,
            int Status, bool isDeleted,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<StoreResponse> AddStoreAsync(Store store, CancellationToken cancellationToken = default);
        Task<List<StoreResponse>> AddStoresAsync(List<Store> stores, CancellationToken cancellationToken = default);
        Task<StoreResponse> UpdateStoreAsync(Store store, CancellationToken cancellationToken = default);
        Task<List<StoreResponse>> UpdateStoresAsync(List<Store> stores, CancellationToken cancellationToken = default);
        Task<bool> DeleteStoreAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteStoreAsync(long id, CancellationToken cancellationToken = default);

    }
}

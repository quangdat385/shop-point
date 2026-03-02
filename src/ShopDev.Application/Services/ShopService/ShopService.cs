namespace ShopDev.Application.Services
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
    public class ShopService : IShopService
    {
        public readonly IShopRepository _shopRepository;
        public readonly IStoreRepository _storeRepository;
        public readonly IShopManagerRepository _shopManagerRepository;
        public ShopService(
            IShopRepository shopRepository,
            IStoreRepository storeRepository,
            IShopManagerRepository shopManagerRepository
        )
        {
            _shopRepository = shopRepository;
            _storeRepository = storeRepository;
            _shopManagerRepository = shopManagerRepository;
        }
        // shop endpoints
        public async Task<ShopResponse> GetShopByIdAsync(
            bool isAdmin,
            long id,
            int status,
            bool isDeleted,
            CancellationToken cancellationToken = default)
        {
            var shop = await _shopRepository.GetShopByIdAsync(id, status, isDeleted, cancellationToken);
            if (shop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (isAdmin)
            {
                return ToShopResponseMapper.ToAdminShopResponse(shop);
            }
            return ToShopResponseMapper.ToShopResponse(shop);
        }
        public async Task<ShopResponse> CheckShopExistAsync(
            long id, CancellationToken cancellationToken = default)
        {
            var shop = await _shopRepository.CheckShopExistAsync(id, cancellationToken);
            if (shop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }
            return ToShopResponseMapper.ToShopResponse(shop);

        }
        public async Task<ShopResponse> ShopNameExistsAsync(
            bool isAdmin,
            string shopName, CancellationToken cancellationToken = default)
        {
            var shop = await _shopRepository.ShopNameExistsAsync(shopName, cancellationToken);
            if (shop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (isAdmin)
            {
                return ToShopResponseMapper.ToAdminShopResponse(shop);
            }
            return ToShopResponseMapper.ToShopResponse(shop);
        }
        public async Task<PaginationResponse<ShopResponse>> GetAllShopsAsync(
            bool isAdmin,
            int status,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var shops = await _shopRepository.GetAllShopsAsync(status, isDeleted, sortBy, page, limit, cancellationToken);
            var items = isAdmin ? ToShopResponseMapper.ToAdminShopResponseList(shops.Items)
                : ToShopResponseMapper.ToShopResponseList(shops.Items);
            return new PaginationResponse<ShopResponse>
            {
                CurrentPage = shops.CurrentPage,
                PageSize = shops.PageSize,
                TotalItems = shops.TotalItems,
                TotalPages = shops.TotalPages,
                Items = items
            };
        }
        public async Task<ShopResponse> AddShopAsync(Shop shop, CancellationToken cancellationToken = default)
        {
            var addedShop = await _shopRepository.AddShopAsync(shop, cancellationToken);
            return ToShopResponseMapper.ToShopResponse(addedShop);
        }
        public async Task<List<ShopResponse>> AddShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default)
        {
            var addedShops = await _shopRepository.AddShopsAsync(shops, cancellationToken);
            return ToShopResponseMapper.ToShopResponseList(addedShops);
        }
        public async Task<ShopResponse> UpdateShopAsync(bool isAdmin, Shop shop, CancellationToken cancellationToken = default)
        {
            var existingShop = await _shopRepository.CheckShopExistAsync(shop.Id, cancellationToken);
            if (existingShop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (existingShop.IsDeleted && isAdmin)
            {
                throw new AppValidationException("Cannot update a deleted shop", AppErrorCode.INVALID_OPERATION, 400);
            }
            if (shop.ShopName != " ")
            {
                existingShop.ShopName = shop.ShopName;
            }
            if (shop.OwnerId != 0)
            {
                existingShop.OwnerId = shop.OwnerId;
            }
            if (shop.Status != -1)
            {
                existingShop.Status = shop.Status;
            }
            var updatedShop = await _shopRepository.UpdateShopAsync(existingShop, cancellationToken);
            if (isAdmin)
            {
                return ToShopResponseMapper.ToAdminShopResponse(updatedShop);
            }
            return ToShopResponseMapper.ToShopResponse(updatedShop);
        }
        public async Task<List<ShopResponse>> UpdateShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default)
        {
            var updatedShops = new List<Shop>();
            foreach (var shop in shops)
            {
                var existingShop = await _shopRepository.CheckShopExistAsync(shop.Id, cancellationToken);
                if (existingShop == null)
                {
                    throw new AppValidationException($"Shop with ID {shop.Id} not found", AppErrorCode.NOT_FOUND, 404);
                }
                if (shop.ShopName != " ")
                {
                    existingShop.ShopName = shop.ShopName;
                }
                if (shop.OwnerId != 0)
                {
                    existingShop.OwnerId = shop.OwnerId;
                }
                if (shop.Status != -1)
                {
                    existingShop.Status = shop.Status;
                }
                updatedShops.Add(existingShop);
            }
            var resultShops = await _shopRepository.UpdateShopsAsync(updatedShops, cancellationToken);
            return ToShopResponseMapper.ToShopResponseList(resultShops);
        }
        public async Task<bool> SoftDeleteShopAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _shopRepository.SoftDeleteShopAsync(id, cancellationToken);
        }
        public async Task<bool> DeleteShopAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _shopRepository.DeleteShopAsync(id, cancellationToken);
        }
        // Shop Manager endpoints
        public async Task<ShopManagerResponse> GetShopManagerByIdAsync(
            bool isAdmin,
            long id, CancellationToken cancellationToken = default)
        {
            var shopManager = await _shopManagerRepository.GetShopManagerByIdAsync(id, cancellationToken);
            if (shopManager == null)
            {
                throw new AppValidationException("Shop Manager not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (isAdmin)
            {
                return ToShopManagerResponseMapper.ToAdminShopManagerResponse(shopManager);
            }
            return ToShopManagerResponseMapper.ToShopManagerResponse(shopManager);
        }
        public async Task<ShopManagerResponse> CheckShopManagerExistAsync(
            long id, CancellationToken cancellationToken = default)
        {
            var shopManager = await _shopManagerRepository.CheckShopManagerExistAsync(id, cancellationToken);
            if (shopManager == null)
            {
                throw new AppValidationException("Shop Manager not found", AppErrorCode.NOT_FOUND, 404);
            }
            return ToShopManagerResponseMapper.ToShopManagerResponse(shopManager);
        }
        public async Task<PaginationResponse<ShopManagerResponse>> GetAllShopManagersAsync(
            bool isAdmin,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
            {
            var shopManagers = await _shopManagerRepository.GetAllShopManagersAsync(sortBy, page, limit, cancellationToken);
            var items = isAdmin ? ToShopManagerResponseMapper.ToAdminShopManagerResponseList(shopManagers.Items)
                : ToShopManagerResponseMapper.ToShopManagerResponseList(shopManagers.Items);
            return new PaginationResponse<ShopManagerResponse>
            {
                CurrentPage = shopManagers.CurrentPage,
                PageSize = shopManagers.PageSize,
                TotalItems = shopManagers.TotalItems,
                TotalPages = shopManagers.TotalPages,
                Items = items
            };
        }
        public async Task<ShopManagerResponse> AddShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default)
        {
            var addedShopManager = await _shopManagerRepository.AddShopManagerAsync(shopManager, cancellationToken);
            return ToShopManagerResponseMapper.ToShopManagerResponse(addedShopManager);
        }
        public async Task<List<ShopManagerResponse>> AddShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default)
        {
            var addedShopManagers = await _shopManagerRepository.AddShopManagersAsync(shopManagers, cancellationToken);
            return ToShopManagerResponseMapper.ToShopManagerResponseList(addedShopManagers);
        }
        public async Task<ShopManagerResponse> UpdateShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default)
        {
            var existingShopManager = await _shopManagerRepository.CheckShopManagerExistAsync(shopManager.Id, cancellationToken);
            if (existingShopManager == null)
            {
                throw new AppValidationException("Shop Manager not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (shopManager.UserId != -1)
            {
                existingShopManager.UserId = shopManager.UserId;
            }
            if (shopManager.ShopId != -1)
            {
                existingShopManager.ShopId = shopManager.ShopId;
            }
            if (shopManager.StoreId != -1)
            {
                existingShopManager.StoreId = shopManager.StoreId;
            }
            var updatedShopManager = await _shopManagerRepository.UpdateShopManagerAsync(existingShopManager, cancellationToken);
            return ToShopManagerResponseMapper.ToShopManagerResponse(updatedShopManager);
        }
        public async Task<List<ShopManagerResponse>> UpdateShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default)
        {
            var updatedShopManagers = new List<ShopManager>();
            foreach (var shopManager in shopManagers)
            {
                var existingShopManager = await _shopManagerRepository.CheckShopManagerExistAsync(shopManager.Id, cancellationToken);
                if (existingShopManager == null)
                {
                    throw new AppValidationException($"Shop Manager with ID {shopManager.Id} not found", AppErrorCode.NOT_FOUND, 404);
                }
                if (shopManager.UserId != -1)
                {
                    existingShopManager.UserId = shopManager.UserId;
                }
                if (shopManager.ShopId != -1)
                {
                    existingShopManager.ShopId = shopManager.ShopId;
                }
                if (shopManager.StoreId != -1)
                {
                    existingShopManager.StoreId = shopManager.StoreId;
                }
                updatedShopManagers.Add(existingShopManager);
            }
            var resultShopManagers = await _shopManagerRepository.UpdateShopManagersAsync(updatedShopManagers, cancellationToken);
            return ToShopManagerResponseMapper.ToShopManagerResponseList(resultShopManagers);
        }
        public async Task<bool> DeleteShopManagerAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _shopManagerRepository.DeleteShopManagerAsync(id, cancellationToken);
        }
        // Store endpoints
        public async Task<StoreResponse> GetStoreByIdAsync(
            bool isAdmin,
            long id, int status, bool isDeleted, CancellationToken cancellationToken = default)
        {
            var store = await _storeRepository.GetStoreByIdAsync(id, status, isDeleted, cancellationToken);
            if (store == null)
            {
                throw new AppValidationException("Store not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (isAdmin)
            {
                return ToStoreResponseMapper.ToAdminStoreResponse(store);
            }
            return ToStoreResponseMapper.ToStoreResponse(store);
        }
        public async Task<StoreResponse> CheckStoreExistAsync(
            long id, CancellationToken cancellationToken = default)
        {
            var store = await _storeRepository.CheckStoreExistAsync(id, cancellationToken);
            if (store == null)
            {
                throw new AppValidationException("Store not found", AppErrorCode.NOT_FOUND, 404);
            }
            return ToStoreResponseMapper.ToStoreResponse(store);
        }
        public async Task<PaginationResponse<StoreResponse>> GetAllStoresAsync(
            bool isAdmin,
            int status, bool isDeleted,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var stores = await _storeRepository.GetAllStoresAsync(status, isDeleted, sortBy, page, limit, cancellationToken);
            var items = isAdmin ? ToStoreResponseMapper.ToAdminStoreResponseList(stores.Items) : ToStoreResponseMapper.ToStoreResponseList(stores.Items);
            return new PaginationResponse<StoreResponse>
            {
                CurrentPage = stores.CurrentPage,
                PageSize = stores.PageSize,
                TotalItems = stores.TotalItems,
                TotalPages = stores.TotalPages,
                Items = items
            };
        }
        public async Task<StoreResponse> AddStoreAsync(Store store, CancellationToken cancellationToken = default)
        {
            var addedStore = await _storeRepository.AddStoreAsync(store, cancellationToken);
            return ToStoreResponseMapper.ToStoreResponse(addedStore);
        }
        public async Task<List<StoreResponse>> AddStoresAsync(List<Store> stores, CancellationToken cancellationToken = default)
        {
            var addedStores = await _storeRepository.AddStoresAsync(stores, cancellationToken);
            return ToStoreResponseMapper.ToAdminStoreResponseList(addedStores);
        }
        public async Task<StoreResponse> UpdateStoreAsync(
            Store store, CancellationToken cancellationToken = default)
        {
            var existingStore = await _storeRepository.CheckStoreExistAsync(store.Id, cancellationToken);
            if (existingStore == null)
            {
                throw new AppValidationException("Store not found", AppErrorCode.NOT_FOUND, 404);
            }
            if (store.StoreName != " ")
            {
                existingStore.StoreName = store.StoreName;
            }
            if (store.ShopId != 0)
            {
                existingStore.ShopId = store.ShopId;
            }
            if (store.Status != -1)
            {
                existingStore.Status = store.Status;
            }
            var updatedStore = await _storeRepository.UpdateStoreAsync(existingStore, cancellationToken);
            return ToStoreResponseMapper.ToStoreResponse(updatedStore);
        }
        public async Task<List<StoreResponse>> UpdateStoresAsync(List<Store> stores, CancellationToken cancellationToken = default)
        {
            var updatedStores = new List<Store>();
            foreach (var store in stores)
            {
                var existingStore = await _storeRepository.CheckStoreExistAsync(store.Id, cancellationToken);
                if (existingStore == null)
                {
                    throw new AppValidationException($"Store with ID {store.Id} not found", AppErrorCode.NOT_FOUND, 404);
                }
                if (store.StoreName != " ")
                {
                    existingStore.StoreName = store.StoreName;
                }
                if (store.ShopId != 0)
                {
                    existingStore.ShopId = store.ShopId;
                }
                if (store.Status != -1)
                {
                    existingStore.Status = store.Status;
                }
                updatedStores.Add(existingStore);
            }
            var resultStores = await _storeRepository.UpdateStoresAsync(updatedStores, cancellationToken);
            return ToStoreResponseMapper.ToAdminStoreResponseList(resultStores);
        }
        public async Task<bool> DeleteStoreAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _storeRepository.DeleteStoreAsync(id, cancellationToken);
        }
        public async Task<bool> SoftDeleteStoreAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _storeRepository.SoftDeleteStoreAsync(id, cancellationToken);
        }
    }
}


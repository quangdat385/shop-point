namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Application.Exceptions;
    using ShopDev.Domain.Entities;
    using System;
    using ShopDev.Application.Utils;
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Shared;
    using ShopDev.Application.Mapper;
    using System.Linq;

    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IInvenReservationRepository _invenReservationRepository;
        private readonly IProductService _productService;
        private readonly IShopService _shopService;
        private readonly IUserService _userService;
        private readonly ICacheService _cacheService;
        private readonly IOrderService _orderService;
        private readonly IRedisCacheService _redisCacheService;

        private const string CacheKeyPrefix = "inventories:";

        public InventoryService(
            IInventoryRepository inventoryRepository,
            IInvenReservationRepository invenReservationRepository,
            IProductService productService,
            IShopService shopService,
            IUserService userService,
            ICacheService cacheService,
            IRedisCacheService redisCacheService,
            IOrderService orderService
        )
        {
            _inventoryRepository = inventoryRepository;
            _invenReservationRepository = invenReservationRepository;
            _productService = productService;
            _shopService = shopService;
            _userService = userService;
            _cacheService = cacheService;
            _redisCacheService = redisCacheService;
            _orderService = orderService;
        }

        #region Get Methods

        public async Task<InventoryResponse> GetInventoryByProductSkuShopAsync(
            bool isAdmin,
            long productId,
            long skuId,
            long shopId,
            CancellationToken cancellationToken = default)
        {
            Inventory? inventory = await _inventoryRepository.GetInventoryByProductSkuShopAsync(
                productId, skuId, shopId, cancellationToken);

            if (inventory == null)
            {
                throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
            }

            var response = isAdmin
                ? ToInventoryResponseMapper.ToAdminInventoryResponse(inventory)
                : ToInventoryResponseMapper.ToInventoryResponse(inventory);

            return response;
        }

        public async Task<InventoryResponse> GetInventoryByIdAsync(
            long inventoryId,
            CancellationToken cancellationToken = default)
        {
            string cacheKey = CacheKeyPrefix + "inventory:" + inventoryId;
            string lockKey = CacheKeyPrefix + "lock:" + inventoryId;

            // Check local cache first
            var cachedInventory = await _cacheService.GetAsync<Inventory>(cacheKey);
            if (cachedInventory != null)
            {
                return ToInventoryResponseMapper.ToInventoryResponse(cachedInventory);
            }

            // Check distributed cache
            var distributedCacheInventory = await _redisCacheService.GetAsync<Inventory>(cacheKey);
            if (distributedCacheInventory != null)
            {
                // Also set to local cache
                await _cacheService.SetAsync(cacheKey, distributedCacheInventory, TimeSpan.FromMinutes(5));
                return ToInventoryResponseMapper.ToInventoryResponse(distributedCacheInventory);
            }

            // Execute with lock to prevent cache stampede
            (bool success, Inventory? result) = await _redisCacheService.ExecuteWithLockAsync<Inventory>(
                lockKey,
                async (ct) =>
                {
                    // Double-check cache inside the lock
                    var doubleCheckedCache = await _redisCacheService.GetAsync<Inventory>(cacheKey);
                    if (doubleCheckedCache != null)
                    {
                        return doubleCheckedCache;
                    }

                    Inventory? inventoryDb = await _inventoryRepository.GetInventoryByIdAsync(inventoryId, ct);
                    if (inventoryDb == null)
                    {
                        throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
                    }

                    // Cache the result
                    await _cacheService.SetAsync(cacheKey, inventoryDb, TimeSpan.FromMinutes(30));
                    await _redisCacheService.SetAsync(cacheKey, inventoryDb, TimeSpan.FromMinutes(30));

                    return inventoryDb;
                },
                lockDuration: TimeSpan.FromSeconds(30),
                maxRetries: 5,
                retryDelayMs: 200,
                ct: cancellationToken
            );

            if (!success || result == null)
            {
                throw new AppValidationException("Could not acquire lock to get inventory", AppErrorCode.INTERNAL_SERVER_ERROR, 500);
            }

            return ToInventoryResponseMapper.ToInventoryResponse(result);
        }
        public async Task<InventoryResponse> CheckInventoryExist(
            long inventoryId,
            CancellationToken cancellationToken = default)
        {
            Inventory? inventory = await _inventoryRepository.CheckInventoryExist(inventoryId, cancellationToken);

            if (inventory == null)
            {
                throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
            }

            return ToInventoryResponseMapper.ToInventoryResponse(inventory);
        }

        public async Task<InventoryResponse> GetInventoryBySkuId(
            long skuId,
            CancellationToken cancellationToken = default)
        {
            Inventory? inventory = await _inventoryRepository.GetInventoryBySkuId(skuId, cancellationToken);

            if (inventory == null)
            {
                throw new AppValidationException("Inventory not found for this SKU", AppErrorCode.NOT_FOUND, 404);
            }

            return ToInventoryResponseMapper.ToInventoryResponse(inventory);
        }

        #endregion

        #region Get Pagination Methods

        public async Task<PaginationResponse<InventoryResponse>> GetInventoriesByShopIdAsync(
            long shopId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            // Validate shop exists
            var shop = await _shopService.CheckShopExistAsync(shopId, cancellationToken);
            if (shop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }

            var result = await _inventoryRepository.GetInventoriesByShopIdAsync(
                shopId, sortBy, page, limit, cancellationToken);

            var responseItems = result.Items != null
                ? ToInventoryResponseMapper.ToInventoryResponseList(result.Items.ToList())
                : new List<InventoryResponse>();

            return new PaginationResponse<InventoryResponse>
            {
                Items = responseItems,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }

        public async Task<PaginationResponse<InventoryResponse>> GetInventoriesByStoreIdAsync(
            long storeId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var result = await _inventoryRepository.GetInventoriesByStoreIdAsync(
                storeId, sortBy, page, limit, cancellationToken);

            var responseItems = result.Items != null
                ? ToInventoryResponseMapper.ToInventoryResponseList(result.Items.ToList())
                : new List<InventoryResponse>();

            return new PaginationResponse<InventoryResponse>
            {
                Items = responseItems,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }

        public async Task<PaginationResponse<InventoryResponse>> GetInventoriesByProductIdAsync(
            long productId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            // Validate product exists
            var product = await _productService.CheckProductExistAsync(productId, cancellationToken);
            if (product == null)
            {
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            }

            var result = await _inventoryRepository.GetInventoriesByProductIdAsync(
                productId, sortBy, page, limit, cancellationToken);

            var responseItems = result.Items != null
                ? ToInventoryResponseMapper.ToInventoryResponseList(result.Items.ToList())
                : new List<InventoryResponse>();

            return new PaginationResponse<InventoryResponse>
            {
                Items = responseItems,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }

        #endregion

        #region Create, Update, Delete Methods

        public async Task<InventoryResponse> CreateInventoryAsync(
            Inventory inventory,
            CancellationToken cancellationToken = default)
        {
            // Validate product exists
            var product = await _productService.CheckProductExistAsync(inventory.ProductId, cancellationToken);
            if (product == null)
            {
                throw new AppValidationException("Product not found", AppErrorCode.NOT_FOUND, 404);
            }

            // Validate shop exists
            var shop = await _shopService.CheckShopExistAsync(inventory.ShopId, cancellationToken);
            if (shop == null)
            {
                throw new AppValidationException("Shop not found", AppErrorCode.NOT_FOUND, 404);
            }

            // Check if inventory already exists for this product-sku-shop combination
            var existingInventory = await _inventoryRepository.GetInventoryByProductSkuShopAsync(
                inventory.ProductId, inventory.SkuId, inventory.ShopId, cancellationToken);

            if (existingInventory != null)
            {
                throw new AppValidationException(
                    "Inventory already exists for this product, SKU and shop combination",
                    AppErrorCode.CONFLICT_ERROR,
                    409);
            }

            // Validate stock quantity
            if (inventory.InvenStock < 0)
            {
                throw new AppValidationException(
                    "Inventory stock cannot be negative",
                    AppErrorCode.BAD_REQUEST,
                    400);
            }
            var createdInventory = await _inventoryRepository.CreateInventoryAsync(inventory, cancellationToken);

            // Invalidate related caches
            await InvalidateInventoryCacheAsync(createdInventory);

            return ToInventoryResponseMapper.ToInventoryResponse(createdInventory);
        }

        public async Task<InventoryResponse> UpdateInventoryAsync(
            Inventory inventory,
            CancellationToken cancellationToken = default)
        {
            // Check if inventory exists
            var existingInventory = await _inventoryRepository.GetInventoryByIdAsync(inventory.Id, cancellationToken);
            if (existingInventory == null)
            {
                throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
            }

            // Validate stock quantity
            if (inventory.InvenStock < 0)
            {
                throw new AppValidationException(
                    "Inventory stock cannot be negative",
                    AppErrorCode.BAD_REQUEST,
                    400);
            }

            // Update fields
            existingInventory.InvenStock = inventory.InvenStock;
            existingInventory.StoreId = inventory.StoreId;

            var updatedInventory = await _inventoryRepository.UpdateInventoryAsync(existingInventory, cancellationToken);

            // Invalidate related caches
            await InvalidateInventoryCacheAsync(updatedInventory);

            return ToInventoryResponseMapper.ToInventoryResponse(updatedInventory);
        }

        public async Task<bool> DeleteInventoryAsync(
            long inventoryId,
            CancellationToken cancellationToken = default)
        {
            // Check if inventory exists
            var existingInventory = await _inventoryRepository.GetInventoryByIdAsync(inventoryId, cancellationToken);
            if (existingInventory == null)
            {
                throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
            }

            // Check if inventory has reservations
            if (existingInventory.InventoryReservations != null && existingInventory.InventoryReservations.Count > 0)
            {
                throw new AppValidationException(
                    "Cannot delete inventory with active reservations",
                    AppErrorCode.BAD_REQUEST,
                    400);
            }

            var result = await _inventoryRepository.DeleteInventoryAsync(inventoryId, cancellationToken);

            if (result)
            {
                // Invalidate related caches
                await InvalidateInventoryCacheAsync(existingInventory);
            }

            return result;
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Invalidate all caches related to inventory
        /// </summary>
        private async Task InvalidateInventoryCacheAsync(Inventory inventory)
        {
            var cacheKeys = new List<string>
            {
                $"{CacheKeyPrefix}:inventory:{inventory.Id}",
            };
            foreach (var key in cacheKeys)
            {
                await _cacheService.RemoveAsync(key);
                await _redisCacheService.RemoveAsync(key);
            }
        }

        #endregion
        #region reservation inventory
        public async Task<InvenReservation> CreateInventoryReservationAsync(
            InvenReservation invenReservation,
            CancellationToken cancellationToken = default)
        {
            string cacheKey = CacheKeyPrefix + "inventory:" + invenReservation.InventoryId;
            string lockKey = CacheKeyPrefix + "lock:" + invenReservation.InventoryId;
            // Deduct reserved quantity from inventory stock
            var (success, result) = await _redisCacheService.ExecuteWithLockAsync<InvenReservation>(
                lockKey,
                async (ct) =>
                {
                    // Double-check inventory stock inside the lock
                    Inventory? inventoryDb = await _inventoryRepository.GetInventoryByIdAsync(invenReservation.InventoryId, ct);
                    if (inventoryDb == null)
                    {
                        throw new AppValidationException("Inventory not found", AppErrorCode.NOT_FOUND, 404);
                    }
                    if (inventoryDb.InvenStock < invenReservation.Quantity)
                    {
                        throw new AppValidationException("Insufficient inventory stock", AppErrorCode.BAD_REQUEST, 400);
                    }
                    inventoryDb.InvenStock -= invenReservation.Quantity;
                    var updatedInv = await _inventoryRepository.UpdateInventoryAsync(inventoryDb, ct);
                    // Invalidate related caches
                    await InvalidateInventoryCacheAsync(updatedInv);
                    var createdReservation = await _invenReservationRepository.CreateInvenReservationAsync(invenReservation, cancellationToken);
                    if (createdReservation == null)
                    {
                        throw new AppValidationException("Failed to create inventory reservation", AppErrorCode.INTERNAL_SERVER_ERROR, 500);
                    }
                    return createdReservation;
                },
                lockDuration: TimeSpan.FromSeconds(30),
                maxRetries: 5,
                retryDelayMs: 200,
                ct: cancellationToken
            );
            if (!success || invenReservation == null)
            {
                throw new AppValidationException("Could not acquire lock to create inventory reservation", AppErrorCode.INTERNAL_SERVER_ERROR, 500);
            }
            return invenReservation;
        }
        public async Task<List<InvenReservation>> CreateInventoryReservationsAsync(
            Order order,
            Cart cart,
            CancellationToken cancellationToken = default)
        {
            var reservations = new List<InvenReservation>();
            for (int i = 0; i < cart.Items.Count; i++)
            {
                var cartItem = cart.Items[i];
                var inventory = await _inventoryRepository.GetInventoryBySkuId(cartItem.SkuId, cancellationToken);
                if (inventory == null)
                {
                    throw new AppValidationException("Inventory not found for SKU: " + cartItem.SkuId, AppErrorCode.NOT_FOUND, 404);
                }
                var invenReservation = new InvenReservation
                {
                    InventoryId = inventory.Id,
                    Quantity = cartItem.Quantity,
                    CartId = cart.Id,
                    CartItemId = cartItem.Id,
                };
                reservations.Add(invenReservation);
            }
            var reservationResponses = new List<InvenReservation>();

            foreach (var reservation in reservations)
            {
                var response = await CreateInventoryReservationAsync(reservation, cancellationToken);
                reservationResponses.Add(response);
            }
            return reservationResponses;

        }
        #endregion
    }
}

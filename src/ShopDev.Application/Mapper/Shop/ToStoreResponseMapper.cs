namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;

    public static class ToStoreResponseMapper
    {
        public static StoreResponse ToStoreResponse(Store store)
        {
            return new StoreResponse
            {
                Id = store.Id,
                StoreName = store.StoreName,
                ShopId = store.ShopId,
                StoreManagers = store.StoreManagers != null ? ToShopManagerResponseMapper.ToShopManagerResponseList(store.StoreManagers) : new(),
                Shop = ToShopResponseMapper.ToShopResponse(store.Shop)
            };
        }

        public static List<StoreResponse> ToStoreResponseList(List<Store> stores)
        {
            List<StoreResponse> storeResponses = new List<StoreResponse>();
            foreach (var store in stores)
            {
                storeResponses.Add(ToStoreResponse(store));
            }
            return storeResponses;
        }

        public static StoreResponse ToAdminStoreResponse(Store store)
        {
            return new StoreResponse
            {
                Id = store.Id,
                StoreName = store.StoreName,
                ShopId = store.ShopId,
                CreatedAt = store.CreatedAt != default ? store.CreatedAt : default,
                UpdatedAt = store.UpdatedAt != default ? store.UpdatedAt : default,
                StoreManagers = store.StoreManagers != null ? ToShopManagerResponseMapper.ToAdminShopManagerResponseList(store.StoreManagers) : new(),
                Shop = ToShopResponseMapper.ToShopResponse(store.Shop)
            };
        }

        public static List<StoreResponse> ToAdminStoreResponseList(List<Store> stores)
        {
            List<StoreResponse> storeResponses = new List<StoreResponse>();
            foreach (var store in stores)
            {
                storeResponses.Add(ToAdminStoreResponse(store));
            }
            return storeResponses;
        }
    }
}

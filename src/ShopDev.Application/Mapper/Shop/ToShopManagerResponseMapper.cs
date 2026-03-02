namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;

    public static class ToShopManagerResponseMapper
    {
        public static ShopManagerResponse ToShopManagerResponse(ShopManager shopManager)
        {
            return new ShopManagerResponse
            {
                Id = shopManager.Id,
                UserId = shopManager.UserId,
                ShopId = shopManager.ShopId,
                StoreId = shopManager.StoreId,
                UserBase = shopManager.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(shopManager.UserBase) : new UserBaseResponse(),
                Shop = shopManager.Shop != null ? ToShopResponseMapper.ToShopResponse(shopManager.Shop) : new ShopResponse(),
                Store = shopManager.Store != null ? ToStoreResponseMapper.ToStoreResponse(shopManager.Store) : null,
            };
        }

        public static List<ShopManagerResponse> ToShopManagerResponseList(List<ShopManager> shopManagers)
        {
            List<ShopManagerResponse> shopManagerResponses = new List<ShopManagerResponse>();
            foreach (var shopManager in shopManagers)
            {
                shopManagerResponses.Add(ToShopManagerResponse(shopManager));
            }
            return shopManagerResponses;
        }
        public static ShopManagerResponse ToAdminShopManagerResponse(ShopManager shopManager)
        {
            return new ShopManagerResponse
            {
                Id = shopManager.Id,
                UserId = shopManager.UserId,
                ShopId = shopManager.ShopId,
                StoreId = shopManager.StoreId,
                CreatedAt = shopManager.CreatedAt != default ? shopManager.CreatedAt : null,
                UpdatedAt = shopManager.UpdatedAt != default ? shopManager.UpdatedAt : null,
                UserBase = shopManager.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(shopManager.UserBase) : new UserBaseResponse(),
                Shop = shopManager.Shop != null ? ToShopResponseMapper.ToShopResponse(shopManager.Shop) : new ShopResponse(),   
                Store = shopManager.Store != null ? ToStoreResponseMapper.ToAdminStoreResponse(shopManager.Store) : null,
            };
        }

        public static List<ShopManagerResponse> ToAdminShopManagerResponseList(List<ShopManager> shopManagers)
        {
            List<ShopManagerResponse> shopManagerResponses = new List<ShopManagerResponse>();
            foreach (var shopManager in shopManagers)
            {
                shopManagerResponses.Add(ToAdminShopManagerResponse(shopManager));
            }
            return shopManagerResponses;
        }
    }
}

namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;

    public static class ToShopResponseMapper
    {
        public static ShopResponse ToShopResponse(Shop shop)
        {
            return new ShopResponse
            {
                Id = shop.Id,
                ShopName = shop.ShopName,
                OwnerId = shop.OwnerId,
                InventoryId = shop.InventoryId,
                Stores = shop.Stores.Count() > 0 ? ToStoreResponseMapper.ToStoreResponseList(shop.Stores) : new(),
                ShopManagers = shop.ShopManagers.Count > 0 ?
                    ToShopManagerResponseMapper.ToShopManagerResponseList(shop.ShopManagers) : new(),
                Owner = shop.Owner != null ? ToUserBaseResponseMapper.ToUserBaseResponse(shop.Owner) : new(),
                Products = shop.Products.Count > 0 ?
                    ToSdProductResponseMapper.ToSdProductResponseList(shop.Products) : new List<SdProductResponse>(),
                Inventories = shop.Inventories != null && shop.Inventories.Count > 0 ?
                ToInventoryResponseMapper.ToInventoryResponseList(shop.Inventories) :
                new List<InventoryResponse>()
            };
        }

        public static List<ShopResponse> ToShopResponseList(List<Shop> shops)
        {
            List<ShopResponse> shopResponses = new List<ShopResponse>();
            foreach (var shop in shops)
            {
                shopResponses.Add(ToShopResponse(shop));
            }
            return shopResponses;
        }

        public static ShopResponse ToAdminShopResponse(Shop shop)
        {
            return new ShopResponse
            {
                Id = shop.Id,
                ShopName = shop.ShopName,
                OwnerId = shop.OwnerId,
                CreatedAt = shop.CreatedAt != default ? shop.CreatedAt : null,
                UpdatedAt = shop.UpdatedAt != default ? shop.UpdatedAt : null,
                Stores = shop.Stores.Count() > 0 ? ToStoreResponseMapper.ToAdminStoreResponseList(shop.Stores) : new(),
                ShopManagers = shop.ShopManagers.Count > 0 ?
                    ToShopManagerResponseMapper.ToShopManagerResponseList(shop.ShopManagers) : new(),
                Owner = shop.Owner != null ? ToUserBaseResponseMapper.ToUserBaseResponse(shop.Owner) : new UserBaseResponse(),
                Products = shop.Products.Count > 0 ?
                    ToSdProductResponseMapper.ToAdminSdProductResponseList(shop.Products) : new List<SdProductResponse>(),
                Inventories = shop.Inventories != null && shop.Inventories.Count > 0 ?
                ToInventoryResponseMapper.ToAdminInventoryResponseList(shop.Inventories) :
                new List<InventoryResponse>()
            };
        }

        public static List<ShopResponse> ToAdminShopResponseList(List<Shop> shops)
        {
            List<ShopResponse> shopResponses = new List<ShopResponse>();
            foreach (var shop in shops)
            {
                shopResponses.Add(ToAdminShopResponse(shop));
            }
            return shopResponses;
        }

    }
}

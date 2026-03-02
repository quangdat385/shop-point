namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;

    public static class ToInventoryResponseMapper
    {
        public static InventoryResponse ToInventoryResponse(Inventory inventory)
        {
            return new InventoryResponse
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                SkuId = inventory.SkuId,
                ShopId = inventory.ShopId,
                StoreId = inventory.StoreId,
                UserCreated = inventory.UserCreated,
                InvenStock = inventory.InvenStock,
                InvenReservations = inventory.InventoryReservations != null
                    ? ToInvenReservationResponseMapper.ToInvenReservationResponseList(inventory.InventoryReservations)
                    : new List<InvenReservationResponse>(),
                Product = inventory.SdProduct != null
                    ? ToSdProductResponseMapper.ToSdProductResponse(inventory.SdProduct)
                    : null,
                Sku = inventory.Sku != null
                    ? ToSkuResponseMapper.ToSkuResponse(inventory.Sku)
                    : null,
                Store = inventory.Store != null
                    ? ToStoreResponseMapper.ToStoreResponse(inventory.Store)
                    : null,
                Shop = inventory.Shop != null
                    ? ToShopResponseMapper.ToShopResponse(inventory.Shop)
                    : null,
                UserBase = inventory.UserBase != null
                    ? ToUserBaseResponseMapper.ToUserBaseResponse(inventory.UserBase)
                    : null
            };
        }

        public static InventoryResponse ToAdminInventoryResponse(Inventory inventory)
        {
            return new InventoryResponse
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                SkuId = inventory.SkuId,
                ShopId = inventory.ShopId,
                StoreId = inventory.StoreId,
                UserCreated = inventory.UserCreated,
                InvenStock = inventory.InvenStock,
                CreatedAt = inventory.CreatedAt,
                UpdatedAt = inventory.UpdatedAt,
                InvenReservations = inventory.InventoryReservations != null
                    ? ToInvenReservationResponseMapper.ToAdminInvenReservationResponseList(inventory.InventoryReservations)
                    : new List<InvenReservationResponse>(),
                Product = inventory.SdProduct != null
                    ? ToSdProductResponseMapper.ToAdminSdProductResponse(inventory.SdProduct)
                    : null,
                Sku = inventory.Sku != null
                    ? ToSkuResponseMapper.ToAdminSkuResponse(inventory.Sku)
                    : null,
                Store = inventory.Store != null
                    ? ToStoreResponseMapper.ToAdminStoreResponse(inventory.Store)
                    : null,
                Shop = inventory.Shop != null
                    ? ToShopResponseMapper.ToAdminShopResponse(inventory.Shop)
                    : null,
                UserBase = inventory.UserBase != null
                    ? ToUserBaseResponseMapper.ToUserBaseResponse(inventory.UserBase)
                    : null
            };
        }

        public static List<InventoryResponse> ToInventoryResponseList(List<Inventory> inventories)
        {
            List<InventoryResponse> responses = new List<InventoryResponse>();
            foreach (var inventory in inventories)
            {
                responses.Add(ToInventoryResponse(inventory));
            }
            return responses;
        }

        public static List<InventoryResponse> ToAdminInventoryResponseList(List<Inventory> inventories)
        {
            List<InventoryResponse> responses = new List<InventoryResponse>();
            foreach (var inventory in inventories)
            {
                responses.Add(ToAdminInventoryResponse(inventory));
            }
            return responses;
        }
    }
}

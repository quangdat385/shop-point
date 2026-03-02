namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToSkuInventoryResponseMapper
    {
        public static SkuInventoryResponse ToSkuInventoryResponse(SkuInventory skuInventory)
        {
            return new Models.SkuInventoryResponse
            {
                Id = skuInventory.Id,
                SkuNo = skuInventory.SkuNo,
                LocationId = skuInventory.LocationId,
                Stock = skuInventory.Stock,
                Uom = skuInventory.Uom
            };
        }
        public static List<SkuInventoryResponse> ToSkuInventoryResponseList(List<SkuInventory> skuInventories)
        {
            var responses = new List<SkuInventoryResponse>();
            foreach (var skuInventory in skuInventories)
            {
                responses.Add(ToSkuInventoryResponse(skuInventory));
            }
            return responses;
        }
        public static SkuInventoryResponse ToAdminSkuInventoryResponse(SkuInventory skuInventory)
        {
            return new Models.SkuInventoryResponse
            {
                Id = skuInventory.Id,
                SkuNo = skuInventory.SkuNo,
                LocationId = skuInventory.LocationId,
                Stock = skuInventory.Stock,
                Uom = skuInventory.Uom,
                CreatedAt = skuInventory.CreatedAt != default ? skuInventory.CreatedAt : null,
                UpdatedAt = skuInventory.UpdatedAt != default ? skuInventory.UpdatedAt : null
            };
        }
        public static List<SkuInventoryResponse> ToAdminSkuInventoryResponseList(List<SkuInventory> skuInventories)
        {
            var responses = new List<SkuInventoryResponse>();
            foreach (var skuInventory in skuInventories)
            {
                responses.Add(ToAdminSkuInventoryResponse(skuInventory));
            }
            return responses;
        }
    }
}

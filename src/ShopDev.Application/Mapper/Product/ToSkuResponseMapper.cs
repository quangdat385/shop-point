namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Linq;

    public static class ToSkuResponseMapper
    {
        public static SkuResponse ToSkuResponse(Sku sku)
        {
            return new SkuResponse
            {
                Id = sku.Id,
                SkuNo = sku.SkuNo,
                SkuName = sku.SkuName,
                SkuDescription = sku.SkuDescription,
                SkuType = sku.SkuType,
                Status = sku.Status,
                Uom = sku.Uom,
                Sort = sku.Sort,
                SkuPrice = sku.SkuPrice,
                SkuSpecs = sku.SkuSpecs != null 
                    ? ToSkuSpecResponseMapper.ToSkuSpecResponseList(sku.SkuSpecs)
                    : new List<SkuSpecResponse>(),
                SkuAttr = sku.SkuAttr != null
                    ? ToSkuAttrResponseMapper.ToSkuAttrResponse(sku.SkuAttr)
                    : null,
                SkuMedias = sku.SkuMedias != null
                    ? ToSkuMediaResponseMapper.ToSkuMediaResponseList(sku.SkuMedias)
                    : new List<SkuMediaResponse>(),
                SkuInventories = sku.SkuInventories != null
                    ? ToSkuInventoryResponseMapper.ToSkuInventoryResponseList(sku.SkuInventories)
                    : new List<SkuInventoryResponse>(),
                Inventory = sku.Inventory != null ? ToInventoryResponseMapper.ToInventoryResponse(sku.Inventory) : null
            };
        }
        public static SkuResponse ToAdminSkuResponse(Sku sku)
        {
            return new SkuResponse
            {
                Id = sku.Id,
                SkuNo = sku.SkuNo,
                SkuName = sku.SkuName,
                SkuDescription = sku.SkuDescription,
                SkuType = sku.SkuType,
                Status = sku.Status,
                Uom = sku.Uom,
                Sort = sku.Sort,
                SkuPrice = sku.SkuPrice,
                CreatedAt = sku.CreatedAt != default ? sku.CreatedAt : null,
                UpdatedAt = sku.UpdatedAt != default ? sku.UpdatedAt : null,
                SkuSpecs = sku.SkuSpecs != null 
                    ? ToSkuSpecResponseMapper.ToAdminSkuSpecResponseList(sku.SkuSpecs)
                    : new List<SkuSpecResponse>(),
                SkuAttr = sku.SkuAttr != null
                    ? ToSkuAttrResponseMapper.ToAdminSkuAttrResponse(sku.SkuAttr)
                    : null,
                SkuMedias = sku.SkuMedias != null
                    ? ToSkuMediaResponseMapper.ToAdminSkuMediaResponseList(sku.SkuMedias)
                    : new List<SkuMediaResponse>(),
                SkuInventories = sku.SkuInventories != null
                    ? ToSkuInventoryResponseMapper.ToAdminSkuInventoryResponseList(sku.SkuInventories)
                    : new List<SkuInventoryResponse>(),
                Inventory = sku.Inventory != null ? ToInventoryResponseMapper.ToAdminInventoryResponse(sku.Inventory) : null
            };
        }
        public static List<SkuResponse> ToSkuResponseList(List<Sku> skus)
        {
            return skus.Select(sku => ToSkuResponse(sku)).ToList();
        }
        public static List<SkuResponse> ToAdminSkuResponseList(List<Sku> skus)
        {
            return skus.Select(sku => ToAdminSkuResponse(sku)).ToList();
        }
    }
}

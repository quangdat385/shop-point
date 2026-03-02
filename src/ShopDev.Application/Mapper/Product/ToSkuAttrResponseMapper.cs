namespace ShopDev.Application.Mapper;

using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using ShopDev.Application.Utils;

public static class ToSkuAttrResponseMapper
{
    public static SkuAttrResponse ToSkuAttrResponse(SkuAttr attr)
    {
        var skuAttrsDict = JsonSerializerHelper.FromJsonToDictionary(attr.SkuAttrs ?? "{}");
        return new SkuAttrResponse
        {
            Id = attr.Id,
            SkuNo = attr.SkuNo,
            SkuAttrs = skuAttrsDict ?? new Dictionary<string, object>(),
        };
    }
    public static SkuAttrResponse ToAdminSkuAttrResponse(SkuAttr attr)
    {
        var skuAttrsDict = JsonSerializerHelper.FromJsonToDictionary(attr.SkuAttrs ?? "{}");
        return new SkuAttrResponse
        {
            Id = attr.Id,
            SkuNo = attr.SkuNo,
            SkuAttrs = skuAttrsDict ?? new Dictionary<string, object>(),
            CreatedAt = attr.CreatedAt != default ? attr.CreatedAt : null,
            UpdatedAt = attr.UpdatedAt != default ? attr.UpdatedAt : null
        };
    }
}

namespace ShopDev.Application.Mapper;

using ShopDev.Application.Models;
using ShopDev.Domain.Entities;

public static class ToProductSkuResponseMapper
{
    public static ProductSkuResponse ToProductSkuResponse(ProductSku ps)
    {
        return new ProductSkuResponse
        {
            ProductId = ps.ProductId,
            SkuId = ps.SkuId,
            Sku = ps.Sku != null ?
                ToSkuResponseMapper.ToSkuResponse(ps.Sku) : null,
            SdProduct = ps.SdProduct != null ?
                ToSdProductResponseMapper.ToSdProductResponse(ps.SdProduct) : null
        };
    }
    public static ProductSkuResponse ToAdminProductSkuResponse(ProductSku ps)
    {
        return new ProductSkuResponse
        {
            ProductId = ps.ProductId,
            SkuId = ps.SkuId,
            Sku = ps.Sku != null ?
                ToSkuResponseMapper.ToAdminSkuResponse(ps.Sku) : null,
            SdProduct = ps.SdProduct != null ?
                ToSdProductResponseMapper.ToAdminSdProductResponse(ps.SdProduct) : null
        };
    }

    public static List<ProductSkuResponse> ToProductSkuResponseList(List<ProductSku> productSkus)
    {
        var responses = new List<ProductSkuResponse>();
        foreach (var ps in productSkus)
        {
            responses.Add(ToProductSkuResponse(ps));
        }
        return responses;
    }
    public static List<ProductSkuResponse> ToAdminProductSkuResponseList(List<ProductSku> productSkus)
    {
        var responses = new List<ProductSkuResponse>();
        foreach (var ps in productSkus)
        {
            responses.Add(ToAdminProductSkuResponse(ps));
        }
        return responses;
    }
}

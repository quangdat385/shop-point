namespace ShopDev.Application.Mapper;

using ShopDev.Application.Models;
using ShopDev.Domain.Entities;

public static class ToProductDiscountResponseMapper
{
    public static ProductDiscountResponse ToAdminProductDiscountResponse(ProductDiscount pd)
    {
        return new ProductDiscountResponse
        {
            ProductId = pd.ProductId,
            DiscountId = pd.DiscountId,
            Discount = pd.Discount != null ? ToDiscountResponseMapper.ToAdminDiscountResponse(pd.Discount) : null,
            SdProduct = pd.SdProduct != null ? ToSdProductResponseMapper.ToAdminSdProductResponse(pd.SdProduct) : null
        };
    }

    public static List<ProductDiscountResponse> ToAdminProductDiscountResponseList(List<ProductDiscount> productDiscounts)
    {
        var responses = new List<ProductDiscountResponse>();
        foreach (var pd in productDiscounts)
        {
            responses.Add(ToAdminProductDiscountResponse(pd));
        }
        return responses;
    }
    public static ProductDiscountResponse ToProductDiscountResponse(ProductDiscount pd)
    {
        return new ProductDiscountResponse
        {
            ProductId = pd.ProductId,
            DiscountId = pd.DiscountId,
            Discount = pd.Discount != null ? ToDiscountResponseMapper.ToDiscountResponse(pd.Discount) : null,
            SdProduct = pd.SdProduct != null ? ToSdProductResponseMapper.ToSdProductResponse(pd.SdProduct) : null
        };
    }

    public static List<ProductDiscountResponse> ToProductDiscountResponseList(List<ProductDiscount> productDiscounts)
    {
        var responses = new List<ProductDiscountResponse>();
        foreach (var pd in productDiscounts)
        {
            responses.Add(ToProductDiscountResponse(pd));
        }
        return responses;
    }
}

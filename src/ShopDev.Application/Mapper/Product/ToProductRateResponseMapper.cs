namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public static class ToProductRateResponseMapper
    {
        public static ProductRateResponse ToProductRateResponse(ProductRate productRate)
        {
            return new ProductRateResponse
            {
                ProductId = productRate.ProductId,
                UserId = productRate.UserId,
                Rating = productRate.Rating,
                User = productRate.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productRate.UserBase) : null,
                Product = productRate.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productRate.SdProduct)
                    : null,
            };
        }

        public static List<ProductRateResponse> ToProductRateResponseList(List<ProductRate> productRates)
        {
            var responses = new List<ProductRateResponse>();
            foreach (var pr in productRates)
            {
                responses.Add(ToProductRateResponse(pr));
            }
            return responses;
        }

        public static ProductRateResponse ToAdminProductRateResponse(ProductRate productRate)
        {
            return new ProductRateResponse
            {
                ProductId = productRate.ProductId,
                UserId = productRate.UserId,
                Rating = productRate.Rating,
                CreatedAt = productRate.CreatedAt != default ? productRate.CreatedAt : null,
                UpdatedAt = productRate.UpdatedAt != default ? productRate.UpdatedAt : null,
                User = productRate.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productRate.UserBase) : null,
                Product = productRate.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productRate.SdProduct)
                    : null,
            };
        }

        public static List<ProductRateResponse> ToAdminProductRateResponseList(List<ProductRate> productRates)
        {
            var responses = new List<ProductRateResponse>();
            foreach (var pr in productRates)
            {
                responses.Add(ToAdminProductRateResponse(pr));
            }
            return responses;
        }
    }
}

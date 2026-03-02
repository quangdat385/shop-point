namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public static class ToProductLikeResponseMapper
    {
        public static ProductLikeResponse ToProductLikeResponse(ProductLike productLike)
        {
            return new ProductLikeResponse
            {
                ProductId = productLike.ProductId,
                UserId = productLike.UserId,
                Status = productLike.Status,
                User = productLike.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productLike.UserBase) : null,
                Product = productLike.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productLike.SdProduct)
                    : null,
            };
        }

        public static List<ProductLikeResponse> ToProductLikeResponseList(List<ProductLike> productLikes)
        {
            var responses = new List<ProductLikeResponse>();
            foreach (var pl in productLikes)
            {
                responses.Add(ToProductLikeResponse(pl));
            }
            return responses;
        }

        public static ProductLikeResponse ToAdminProductLikeResponse(ProductLike productLike)
        {
            return new ProductLikeResponse
            {
                ProductId = productLike.ProductId,
                UserId = productLike.UserId,
                Status = productLike.Status,
                CreatedAt = productLike.CreatedAt != default ? productLike.CreatedAt : null,
                UpdatedAt = productLike.UpdatedAt != default ? productLike.UpdatedAt : null,
                User = productLike.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productLike.UserBase) : null,
                Product = productLike.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productLike.SdProduct)
                    : null
            };
        }

        public static List<ProductLikeResponse> ToAdminProductLikeResponseList(List<ProductLike> productLikes)
        {
            var responses = new List<ProductLikeResponse>();
            foreach (var pl in productLikes)
            {
                responses.Add(ToAdminProductLikeResponse(pl));
            }
            return responses;
        }
    }
}

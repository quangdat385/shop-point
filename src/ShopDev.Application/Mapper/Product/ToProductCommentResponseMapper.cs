namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public static class ToProductCommentResponseMapper
    {
        public static ProductCommentResponse ToProductCommentResponse(ProductComment productComment)
        {
            return new ProductCommentResponse
            {
                ProductId = productComment.ProductId,
                UserId = productComment.UserId,
                Content = productComment.Content,
                Left = productComment.Left,
                Right = productComment.Right,
                Images = productComment.Images != null ? productComment.Images : new List<string>(),
                Videos = productComment.Videos != null ? productComment.Videos : new List<string>(),
                ParentCommentId = productComment.ParentCommentId,
                IsDeleted = productComment.IsDeleted,
                User = productComment.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productComment.UserBase) : null,
                Product = productComment.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productComment.SdProduct)
                    : null,
                ParentComment = productComment.ParentComment != null ?
                    ToProductCommentResponse(productComment.ParentComment)
                    : null,
            };
        }

        public static List<ProductCommentResponse> ToProductCommentResponseList(List<ProductComment> productComments)
        {
            var responses = new List<ProductCommentResponse>();
            foreach (var pc in productComments)
            {
                responses.Add(ToProductCommentResponse(pc));
            }
            return responses;
        }

        public static ProductCommentResponse ToAdminProductCommentResponse(ProductComment productComment)
        {
            return new ProductCommentResponse
            {
                ProductId = productComment.ProductId,
                UserId = productComment.UserId,
                Content = productComment.Content,
                Left = productComment.Left,
                Right = productComment.Right,
                Images = productComment.Images != null ? productComment.Images : new List<string>(),
                Videos = productComment.Videos != null ? productComment.Videos : new List<string>(),
                ParentCommentId = productComment.ParentCommentId,
                IsDeleted = productComment.IsDeleted,
                CreatedAt = productComment.CreatedAt != default ? productComment.CreatedAt : null,
                UpdatedAt = productComment.UpdatedAt != default ? productComment.UpdatedAt : null,
                User = productComment.UserBase != null ?
                    ToUserBaseResponseMapper.ToUserBaseResponse(productComment.UserBase) : null,
                Product = productComment.SdProduct != null ?
                    ToSdProductResponseMapper.ToSdProductResponse(productComment.SdProduct)
                    : null,
                ParentComment = productComment.ParentComment != null ?
                    ToProductCommentResponse(productComment.ParentComment)
                    : null,
            };
        }

        public static List<ProductCommentResponse> ToAdminProductCommentResponseList(List<ProductComment> productComments)
        {
            var responses = new List<ProductCommentResponse>();
            foreach (var pc in productComments)
            {
                responses.Add(ToAdminProductCommentResponse(pc));
            }
            return responses;
        }
    }
}

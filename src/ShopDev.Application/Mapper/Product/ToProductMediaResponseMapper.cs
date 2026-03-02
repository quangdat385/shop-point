namespace ShopDev.Application.Mapper;

using ShopDev.Application.Models;
using ShopDev.Domain.Entities;

public static class ToProductMediaResponseMapper
{
    public static ProductMediaResponse ToProductMediaResponse(ProductMedia media)
    {
        return new ProductMediaResponse
        {
            Id = media.Id,
            ProductId = media.ProductId,
            MediaType = media.MediaType,
            Url = media.Url,
            ThumbnailUrl = media.ThumbnailUrl
        };
    }

    public static List<ProductMediaResponse> ToProductMediaResponseList(List<ProductMedia> medias)
    {
        var responses = new List<ProductMediaResponse>();
        foreach (var media in medias)
        {
            responses.Add(ToProductMediaResponse(media));
        }
        return responses;
    }
    public static ProductMediaResponse ToAdminProductMediaResponse(ProductMedia media)
    {
        return new ProductMediaResponse
        {
            Id = media.Id,
            ProductId = media.ProductId,
            MediaType = media.MediaType,
            Url = media.Url,
            ThumbnailUrl = media.ThumbnailUrl,
            CreatedAt = media.CreatedAt != default ? media.CreatedAt : null,
            UpdatedAt = media.UpdatedAt != default ? media.UpdatedAt : null
        };
    }

    public static List<ProductMediaResponse> ToAdminProductMediaResponseList(List<ProductMedia> medias)
    {
        var responses = new List<ProductMediaResponse>();
        foreach (var media in medias)
        {
            responses.Add(ToAdminProductMediaResponse(media));
        }
        return responses;
    }
}

namespace ShopDev.Application.Mapper
{
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Models;
    public class ToSkuMediaResponseMapper
    {
        public static SkuMediaResponse ToSkuMediaResponse(SkuMedia skuMedia)
        {
            return new SkuMediaResponse
            {
                Id = skuMedia.Id,
                SkuNo = skuMedia.SkuNo,
                MediaType = skuMedia.MediaType,
                Url = skuMedia.Url,
                ThumbnailUrl = skuMedia.ThumbnailUrl
            };
        }
        public static SkuMediaResponse ToAdminSkuMediaResponse(SkuMedia skuMedia)
        {
            return new SkuMediaResponse
            {
                Id = skuMedia.Id,
                SkuNo = skuMedia.SkuNo,
                MediaType = skuMedia.MediaType,
                Url = skuMedia.Url,
                ThumbnailUrl = skuMedia.ThumbnailUrl,
                CreatedAt = skuMedia.CreatedAt != default ? skuMedia.CreatedAt : null,
                UpdatedAt = skuMedia.UpdatedAt != default ? skuMedia.UpdatedAt : null,
            };
        }
        public static List<SkuMediaResponse> ToSkuMediaResponseList(List<SkuMedia> skuMedias)
        {
            List<SkuMediaResponse> response = new List<SkuMediaResponse>();
            foreach (var skuMedia in skuMedias)
            {
                response.Add(ToSkuMediaResponse(skuMedia));
            }
            return response;
        }
        public static List<SkuMediaResponse> ToAdminSkuMediaResponseList(List<SkuMedia> skuMedias)
        {
            List<SkuMediaResponse> response = new List<SkuMediaResponse>();
            foreach (var skuMedia in skuMedias)
            {
                response.Add(ToAdminSkuMediaResponse(skuMedia));
            }
            return response;
        }
    }

}

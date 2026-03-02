namespace ShopDev.Application.Mapper
{
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Models;
    public class ToSkuSpecResponseMapper
    {
        public static SkuSpecResponse ToSkuSpecResponse(SkuSpec skuSpec)
        {
            return new SkuSpecResponse
            {
                Id = skuSpec.Id,
                SkuNo = skuSpec.SkuNo,
                SpecName = skuSpec.SpecName,
                SpecValue = skuSpec.SpecValue,
                Sort = skuSpec.Sort
            };
        }
        public static SkuSpecResponse ToAdminSkuSpecResponse(SkuSpec skuSpec)
        {
            return new SkuSpecResponse
            {
                Id = skuSpec.Id,
                SkuNo = skuSpec.SkuNo,
                SpecName = skuSpec.SpecName,
                SpecValue = skuSpec.SpecValue,
                Sort = skuSpec.Sort,
                CreatedAt = skuSpec.CreatedAt != default ? skuSpec.CreatedAt : null,
                UpdatedAt = skuSpec.UpdatedAt != default ? skuSpec.UpdatedAt : null
            };
        }
        public static List<SkuSpecResponse> ToSkuSpecResponseList(List<SkuSpec> skuSpecs)
        {
            List<SkuSpecResponse> responses = new List<SkuSpecResponse>();
            foreach (var skuSpec in skuSpecs)
            {
                responses.Add(ToSkuSpecResponse(skuSpec));
            }
            return responses;
        }
        public static List<SkuSpecResponse> ToAdminSkuSpecResponseList(List<SkuSpec> skuSpecs)
        {
            List<SkuSpecResponse> responses = new List<SkuSpecResponse>();
            foreach (var skuSpec in skuSpecs)
            {
                responses.Add(ToAdminSkuSpecResponse(skuSpec));
            }
            return responses;
        }
    }
}

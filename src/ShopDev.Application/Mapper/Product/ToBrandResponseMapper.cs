namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToBrandResponseMapper
    {
        public static BrandResponse ToBrandResponse(Brand brand)
        {
            return new BrandResponse
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LogoUrl = brand.LogoUrl
            };
        }
        public static List<BrandResponse> ToBrandResponseList(List<Brand> brands)
        {
            List<BrandResponse> brandResponses = new List<BrandResponse>();
            foreach (var brand in brands)
            {
                brandResponses.Add(ToBrandResponse(brand));
            }
            return brandResponses;
        }
        public static BrandResponse ToAdminBrandResponse(Brand brand)
        {
            return new BrandResponse
            {
                Id = brand.Id,
                Name = brand.Name,
                Description = brand.Description,
                LogoUrl = brand.LogoUrl,
                CreatedAt = brand.CreatedAt != default ? brand.CreatedAt : default,
                UpdatedAt = brand.UpdatedAt != default ? brand.UpdatedAt : default
            };
        }
        public static List<BrandResponse> ToAdminBrandResponseList(List<Brand> brands)
        {
            List<BrandResponse> brandResponses = new List<BrandResponse>();
            foreach (var brand in brands)
            {
                brandResponses.Add(ToAdminBrandResponse(brand));
            }
            return brandResponses;
        }
    }
}

namespace ShopDev.Application.Mapper
{


    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public static class ToProductLocationResponseMapper
    {
        public static ProductLocationResponse ToProductLocationResponse(ProductLocation pl)
        {
            return new ProductLocationResponse
            {
                ProductId = pl.ProductId,
                LocationId = pl.LocationId,
                Location = pl.Location != null ?
                    ToLocationResponseMapper.ToLocationResponse(pl.Location)
                    : null,
            };
        }

        public static List<ProductLocationResponse> ToProductLocationResponseList(List<ProductLocation> productLocations)
        {
            var responses = new List<ProductLocationResponse>();
            foreach (var pl in productLocations)
            {
                responses.Add(ToProductLocationResponse(pl));
            }
            return responses;
        }
        public static ProductLocationResponse ToAdminProductLocationResponse(ProductLocation pl)
        {
            return new ProductLocationResponse
            {
                ProductId = pl.ProductId,
                LocationId = pl.LocationId,
                CreatedAt = pl.CreatedAt != default ? pl.CreatedAt : null,
                UpdatedAt = pl.UpdatedAt != default ? pl.UpdatedAt : null,
                Location = pl.Location != null ?
                    ToLocationResponseMapper.ToLocationResponse(pl.Location)
                    : null,
            };
        }

        public static List<ProductLocationResponse> ToAdminProductLocationResponseList(List<ProductLocation> productLocations)
        {
            var responses = new List<ProductLocationResponse>();
            foreach (var pl in productLocations)
            {
                responses.Add(ToAdminProductLocationResponse(pl));
            }
            return responses;
        }
    }
}

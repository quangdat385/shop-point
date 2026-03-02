namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToLocationResponseMapper
    {
        public static LocationResponse ToLocationResponse(Location location)
        {
            return new LocationResponse
            {
                Id = location.Id,
                Name = location.Name,
                Slug = location.Slug,
                Country = location.Country,
                State = location.State,
                City = location.City,
                Address = location.Address,
                Lat = location.Lat,
                Lng = location.Lng,
                IsActive = null
            };
        }
        public static List<LocationResponse> ToLocationResponseList(List<Location> locations)
        {
            List<LocationResponse> locationResponses = new();
            foreach (var location in locations)
            {
                locationResponses.Add(ToLocationResponse(location));
            }
            return locationResponses;
        }
        public static LocationResponse ToAdminLocationResponse(Location location)
        {
            return new LocationResponse
            {
                Id = location.Id,
                Name = location.Name,
                Slug = location.Slug,
                Country = location.Country,
                State = location.State,
                City = location.City,
                Address = location.Address,
                Lat = location.Lat,
                Lng = location.Lng,
                IsActive = location.IsActive,
                CreatedAt = location.CreatedAt != default ? location.CreatedAt : null,
                UpdatedAt = location.UpdatedAt != default ? location.UpdatedAt : null
            };
        }
        public static List<LocationResponse> ToAdminLocationResponseList(List<Location> locations)
        {
            List<LocationResponse> locationResponses = new();
            foreach (var location in locations)
            {
                locationResponses.Add(ToAdminLocationResponse(location));
            }
            return locationResponses;
        }
    }
}

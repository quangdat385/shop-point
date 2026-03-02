namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface ILocationRepository
    {
        Task<Location?> GetLocationByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Location?> GetLocationBySlugAsync(string slug, CancellationToken cancellationToken = default);
        Task<Location?> CheckLocationExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Location>> GetAllLocationsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Location>> SearchLocationAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Location> AddLocationAsync(Location location, CancellationToken cancellationToken = default);
        Task<List<Location>> AddRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default);
        Task<List<Location>> UpdateRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default);
        Task<Location> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default);
        Task<bool> DeleteLocationAsync(long id, CancellationToken cancellationToken = default);
        Task<List<Location>> GetLocationsByCountryAsync(string country, CancellationToken cancellationToken = default);
        Task<List<Location>> GetLocationsByCityAsync(string city, CancellationToken cancellationToken = default);
    }
}

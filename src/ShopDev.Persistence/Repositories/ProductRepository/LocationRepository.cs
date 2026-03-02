namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;

    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _db;

        public LocationRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Location?> GetLocationByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Locations
                .Where(l => l.Id == id)
                .Include(l => l.ProductLocations)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Location?> GetLocationBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            return await _db.Locations
                .Where(l => l.Slug == slug)
                .Include(l => l.ProductLocations)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Location?> CheckLocationExistAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Locations
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
        }

        public async Task<PaginationResponse<Location>> GetAllLocationsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Locations.AsQueryable();
            query = query.Where(l => l.IsActive == isActive);

            if (sortBy != null)
            {
                IOrderedQueryable<Location>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Id) : query.OrderByDescending(l => l.Id))
                            : (ascending ? ordered.ThenBy(l => l.Id) : ordered.ThenByDescending(l => l.Id));
                        break;
                    case "Name":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Name) : query.OrderByDescending(l => l.Name))
                            : (ascending ? ordered.ThenBy(l => l.Name) : ordered.ThenByDescending(l => l.Name));
                        break;
                    case "Country":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Country) : query.OrderByDescending(l => l.Country))
                            : (ascending ? ordered.ThenBy(l => l.Country) : ordered.ThenByDescending(l => l.Country));
                        break;
                    case "City":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.City) : query.OrderByDescending(l => l.City))
                            : (ascending ? ordered.ThenBy(l => l.City) : ordered.ThenByDescending(l => l.City));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.CreatedAt) : query.OrderByDescending(l => l.CreatedAt))
                            : (ascending ? ordered.ThenBy(l => l.CreatedAt) : ordered.ThenByDescending(l => l.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(l => l.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            
            var items = await query
                .Include(l => l.ProductLocations)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<Location>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<PaginationResponse<Location>> SearchLocationAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default)
        {
            var query = _db.Locations.AsQueryable();
            query = query.Where(l => l.IsActive == isActive);

            foreach (var searchBy in searchBies)
            {
                switch (searchBy.Field)
                {
                    case "Name":
                        if (!string.IsNullOrWhiteSpace(searchBy.Value))
                            query = query.Where(l => l.Name.Contains(searchBy.Value));
                        break;
                    case "Country":
                        if (!string.IsNullOrWhiteSpace(searchBy.Value))
                            query = query.Where(l => l.Country.Contains(searchBy.Value));
                        break;
                    case "City":
                        if (!string.IsNullOrWhiteSpace(searchBy.Value))
                            query = query.Where(l => l.City != null && l.City.Contains(searchBy.Value));
                        break;
                    case "Address":
                        if (!string.IsNullOrWhiteSpace(searchBy.Value))
                            query = query.Where(l => l.Address != null && l.Address.Contains(searchBy.Value));
                        break;
                    default:
                        break;
                }
            }

            // Sorting logic
            if (sortBy != null)
            {
                IOrderedQueryable<Location>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Id) : query.OrderByDescending(l => l.Id))
                            : (ascending ? ordered.ThenBy(l => l.Id) : ordered.ThenByDescending(l => l.Id));
                        break;
                    case "Name":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Name) : query.OrderByDescending(l => l.Name))
                            : (ascending ? ordered.ThenBy(l => l.Name) : ordered.ThenByDescending(l => l.Name));
                        break;
                    case "Country":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.Country) : query.OrderByDescending(l => l.Country))
                            : (ascending ? ordered.ThenBy(l => l.Country) : ordered.ThenByDescending(l => l.Country));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(l => l.CreatedAt) : query.OrderByDescending(l => l.CreatedAt))
                            : (ascending ? ordered.ThenBy(l => l.CreatedAt) : ordered.ThenByDescending(l => l.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(l => l.CreatedAt);
            }

            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Include(l => l.ProductLocations)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);

            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<Location>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }

        public async Task<Location> AddLocationAsync(Location location, CancellationToken cancellationToken = default)
        {
            _db.Locations.Add(location);
            await _db.SaveChangesAsync(cancellationToken);

            return location;
        }
        public async Task<List<Location>> AddRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default)
        {
            _db.Locations.AddRange(locations);
            await _db.SaveChangesAsync(cancellationToken);
            return locations;
        }
        public async Task<List<Location>> UpdateRangeLocationAsync(List<Location> locations, CancellationToken cancellationToken = default)
        {
            _db.Locations.UpdateRange(locations);
            await _db.SaveChangesAsync(cancellationToken);
            return locations;
        }

        public async Task<Location> UpdateLocationAsync(Location location, CancellationToken cancellationToken = default)
        {
            _db.Locations.Update(location);
            await _db.SaveChangesAsync(cancellationToken);

            return location;
        }

        public async Task<bool> DeleteLocationAsync(long id, CancellationToken cancellationToken = default)
        {
            var location = await _db.Locations.FindAsync(new object[] { id }, cancellationToken);
            if (location == null)
            {
                return false;
            }

            _db.Locations.Remove(location);
            await _db.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<List<Location>> GetLocationsByCountryAsync(string country, CancellationToken cancellationToken = default)
        {
            return await _db.Locations
                .Where(l => l.Country == country && l.IsActive)
                .Include(l => l.ProductLocations)
                .OrderBy(l => l.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Location>> GetLocationsByCityAsync(string city, CancellationToken cancellationToken = default)
        {
            return await _db.Locations
                .Where(l => l.City == city && l.IsActive)
                .Include(l => l.ProductLocations)
                .OrderBy(l => l.Name)
                .ToListAsync(cancellationToken);
        }
    }
}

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
    using Microsoft.CodeAnalysis.CSharp.Syntax;

    public class AddressRepository : IAddressRepository
    {
        private readonly AppDbContext _db;
        public AddressRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Address?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.Addresses.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<List<Address>> GetByUserIdAsync(long userId,SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.Addresses.AsQueryable();
            query = query.Where(a => a.UserId == userId);
            if (sortBy != null) {
                IOrderedQueryable<Address>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ur => ur.Id) : query.OrderByDescending(ur => ur.Id))
                            : (ascending ? ordered.ThenBy(ur => ur.Id) : ordered.ThenByDescending(ur => ur.Id));
                        break;
                    case "Ward":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ur => ur.Ward) : query.OrderByDescending(ur => ur.Ward))
                            : (ascending ? ordered.ThenBy(ur => ur.Ward) : ordered.ThenByDescending(ur => ur.Ward));
                        break;
                    case "Country":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ur => ur.Country) : query.OrderByDescending(ur => ur.Country))
                            : (ascending ? ordered.ThenBy(ur => ur.Country) : ordered.ThenByDescending(ur => ur.Country));
                        break;
                    default:
                       
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }else{
                query = query.OrderBy(a => a.CreatedAt);
            }
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Address>> GetAllAsync(
            int page,
            int limit,
            SortByRequest sortBy,
            SearchByRequest[] searchBies, CancellationToken cancellationToken = default )
        {
            var query = _db.Addresses.AsQueryable();
            // Apply search filters
            if (searchBies != null && searchBies.Length > 0)
            {
                foreach (var searchBy in searchBies)
                {
                    var field = searchBy.Field;
                    var value = searchBy.Value;

                    // Kiểm tra null trước khi sử dụng EF.Property
                    if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
                    {
                        query = query.Where(c => EF.Property<string>(c, field).Contains(value));
                    }
                }
            }
            if (searchBies != null)
                {
                // Apply sorting
                if (sortBy != null)
                {
                    IOrderedQueryable<Address>? ordered = null;
                    var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                    switch (sortBy.Field)
                    {
                        case "Id":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.Id) : query.OrderByDescending(ur => ur.Id))
                                : (ascending ? ordered.ThenBy(ur => ur.Id) : ordered.ThenByDescending(ur => ur.Id));
                            break;
                        case "City":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.City) : query.OrderByDescending(ur => ur.City))
                                : (ascending ? ordered.ThenBy(ur => ur.City) : ordered.ThenByDescending(ur => ur.City));
                            break;
                        case "Country":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.Country) : query.OrderByDescending(ur => ur.Country))
                                : (ascending ? ordered.ThenBy(ur => ur.Country) : ordered.ThenByDescending(ur => ur.Country));
                            break;
                        case "District":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.District) : query.OrderByDescending(ur => ur.District))
                                : (ascending ? ordered.ThenBy(ur => ur.District) : ordered.ThenByDescending(ur => ur.District));
                            break;
                        default:
                            break;
                    }
                    if (ordered != null)
                    {
                        query = ordered;
                    }
                }
            }
            else
            {
                query = query.OrderBy(a => a.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            // Apply pagination
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var items =  await query.ToListAsync(cancellationToken);
            var totalPages = limit > 0 ? (int)System.Math.Ceiling((totalItems / (double)limit)) : 1;
            var response = new PaginationResponse<Address>
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = limit,
                Items = items
            };
            return response;
        }
        public async Task<Address> AddAsync(Address address, CancellationToken cancellationToken = default)
        {
            _db.Addresses.Add(address);
            await _db.SaveChangesAsync(cancellationToken);
            return address;
        }
        public async Task<Address> UpdateAsync(Address address, CancellationToken cancellationToken = default)
        {
            _db.Addresses.Update(address);
            await _db.SaveChangesAsync(cancellationToken);
            return address;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var address = await _db.Addresses.FindAsync(new object[] { id }, cancellationToken);
            if (address == null)
                return false;
            _db.Addresses.Remove(address);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

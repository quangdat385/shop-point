namespace ShopDev.Persistence.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Collections.Generic;
    using ShopDev.Application.Models;

    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;
        public CustomerRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Customer?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _db.Customers.FindAsync(new object[] { id }, ct);
        }
        public async Task<Customer?> GetByUserIdAsync(long userId, CancellationToken ct)
        {
            return await _db.Customers.FirstOrDefaultAsync(c => c.UserId == userId, ct);
        }
        public async Task<Customer?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken ct)
        {
            return await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
        }
        public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return await _db.Customers.FirstOrDefaultAsync(c => c.Email == email, ct);
        }
        public async Task<PaginationResponse<Customer>> GetAllAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken ct)
        {
            var query = _db.Customers.AsQueryable();

            // Apply search filters
            if (searchBies != null && searchBies.Length > 0)
            {
                foreach (var searchBy in searchBies)
                {
                    var field = searchBy.Field;
                    var value = searchBy.Value;

                    // Kiểm tra null trước khi sử dụng EF.Property
                    Console.WriteLine($"Searching by Field: {field}, Value: {value}");
                    if (!string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(value))
                    {
                        query = query.Where(c => EF.Property<string>(c, field).Contains(value));
                    }
                }
            }
            if (sortBy != null)
            {
                IOrderedQueryable<Customer>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "FirstName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.FirstName) : query.OrderByDescending(c => c.FirstName))
                            : (ascending ? ordered.ThenBy(c => c.FirstName) : ordered.ThenByDescending(c => c.FirstName));
                        break;
                    case "LastName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.LastName) : query.OrderByDescending(c => c.LastName))
                            : (ascending ? ordered.ThenBy(c => c.LastName) : ordered.ThenByDescending(c => c.LastName));
                        break;
                    case "Email":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Email) : query.OrderByDescending(c => c.Email))
                            : (ascending ? ordered.ThenBy(c => c.Email) : ordered.ThenByDescending(c => c.Email));
                        break;
                    case "FullName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.FullName) : query.OrderByDescending(c => c.FullName))
                            : (ascending ? ordered.ThenBy(c => c.FullName) : ordered.ThenByDescending(c => c.FullName));
                        break;
                    default:
                        ordered = query.OrderBy(c => c.Id);
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(c => c.CreatedAt);
            }
            var totalItems = await query.CountAsync(ct);
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var items = await query.ToListAsync();
            var totalPages = limit > 0 ? (int)System.Math.Ceiling((totalItems / (double)limit)) : 1;
            var response = new PaginationResponse<Customer>
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = limit,
                Items = items
            };
            return response;
        }
        public async Task<Customer> AddAsync(Customer customer, CancellationToken ct)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync(ct);
            return customer;
        }
        public async Task<Customer> UpdateAsync(Customer customer, CancellationToken ct)
        {
            _db.Customers.Update(customer);
            await _db.SaveChangesAsync(ct);
            return customer;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct)
        {
            var customer = await _db.Customers.FindAsync(new object[] { id }, ct);
            if (customer == null)
            {
                return false;
            }
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}

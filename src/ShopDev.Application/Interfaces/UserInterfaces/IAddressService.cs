using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ShopDev.Application.Models;

namespace ShopDev.Application.Interfaces
{
    public interface IAddressService
    {
        Task<Address?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<Address>> GetByUserIdAsync(long userId, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Address>> GetAllAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken cancellationToken = default);
        Task<Address> AddAsync(Address address, CancellationToken ct);
        Task<Address> UpdateAsync(Address address, CancellationToken ct);
        Task<bool> DeleteAsync(long id, CancellationToken ct);
    }
}

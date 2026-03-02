namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(long id, CancellationToken ct);
        Task<Customer?> GetByUserIdAsync(long userId, CancellationToken ct);
        Task<Customer?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken ct);
        Task<Customer?> GetByEmailAsync(string email, CancellationToken ct);
        Task<PaginationResponse<Customer>> GetAllAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken ct);
        Task<Customer> AddAsync(Customer customer, CancellationToken ct);
        Task<Customer> UpdateAsync(Customer customer,CancellationToken ct);
        Task<bool> DeleteAsync(long id, CancellationToken ct);
    }
}

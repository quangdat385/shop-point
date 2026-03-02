namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;

    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(
            ICustomerRepository customerRepository
        )
        {
            _customerRepository = customerRepository;
        }
        public async Task<Customer?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _customerRepository.GetByIdAsync(id, ct);
        }
        public async Task<Customer?> GetByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _customerRepository.GetByUserIdAsync(userId, ct);
        }
        public async Task<Customer?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken ct = default)
        {
            return await _customerRepository.GetByPhoneNumberAsync(phoneNumber, ct);
        }
        public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return await _customerRepository.GetByEmailAsync(email, ct);
        }
        public async Task<PaginationResponse<Customer>> GetAllAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken ct = default)
        {
            var items = await _customerRepository.GetAllAsync(page, limit, sortBy, searchBies, ct);
            return items;
        }
        public async Task<Customer> AddAsync(Customer customer, CancellationToken ct = default)
        {
            return await _customerRepository.AddAsync(customer, ct);
        }
        public async Task<Customer> UpdateAsync(Customer customer, CancellationToken ct = default)
        {

            return await _customerRepository.UpdateAsync(customer, ct);
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _customerRepository.DeleteAsync(id, ct);
        }
    }
}

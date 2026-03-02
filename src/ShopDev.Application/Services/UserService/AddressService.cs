namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class AddressService: IAddressService
    {
        private readonly IAddressRepository _addressRepository;
        public AddressService(IAddressRepository addressRepository)
        {
        _addressRepository = addressRepository;
        }

        public async Task<Address?> GetByIdAsync(long id, CancellationToken ct)
        {
            return await _addressRepository.GetByIdAsync(id, ct);
        }

        public async Task<List<Address>> GetByUserIdAsync(long userId, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            return await _addressRepository.GetByUserIdAsync(userId, sortBy, cancellationToken);
        }

        public async Task<PaginationResponse<Address>> GetAllAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken cancellationToken = default)
        {
            return await _addressRepository.GetAllAsync(page, limit, sortBy, searchBies, cancellationToken);
        }

        public async Task<Address> AddAsync(Address address, CancellationToken ct)
        {
            return await _addressRepository.AddAsync(address, ct);
        }

        public async Task<Address> UpdateAsync(Address address, CancellationToken ct)
        {
            return await _addressRepository.UpdateAsync(address, ct);
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken ct)
        {
            return await _addressRepository.DeleteAsync(id, ct);
        }
    }
}

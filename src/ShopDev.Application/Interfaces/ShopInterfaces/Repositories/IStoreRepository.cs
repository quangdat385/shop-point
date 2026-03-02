namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IStoreRepository
    {
        Task<Store?> GetStoreByIdAsync(long id,int Status, bool isDeleted, CancellationToken cancellationToken = default);
        Task<Store?> CheckStoreExistAsync(long id,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Store>> GetAllStoresAsync(
            int Status, bool isDeleted,
            SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Store> AddStoreAsync(Store store, CancellationToken cancellationToken = default);
        Task<List<Store>> AddStoresAsync(List<Store> stores, CancellationToken cancellationToken = default);
        Task<Store> UpdateStoreAsync(Store store, CancellationToken cancellationToken = default);
        Task<List<Store>> UpdateStoresAsync(List<Store> stores, CancellationToken cancellationToken = default);
        Task<bool> DeleteStoreAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteStoreAsync(long id, CancellationToken cancellationToken = default);
    }
}

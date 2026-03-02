namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IShopManagerRepository
    {
        Task<ShopManager?> GetShopManagerByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<ShopManager?> CheckShopManagerExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<ShopManager>> GetAllShopManagersAsync(SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<ShopManager> AddShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default);
        Task<List<ShopManager>> AddShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default);
        Task<ShopManager> UpdateShopManagerAsync(ShopManager shopManager, CancellationToken cancellationToken = default);
        Task<List<ShopManager>> UpdateShopManagersAsync(List<ShopManager> shopManagers, CancellationToken cancellationToken = default);
        Task<bool> DeleteShopManagerAsync(long id, CancellationToken cancellationToken = default);
    }
}

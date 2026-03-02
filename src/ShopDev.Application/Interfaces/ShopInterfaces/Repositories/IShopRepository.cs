namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IShopRepository
    {
        Task<Shop?> GetShopByIdAsync(long id,int status, bool isDeleted, CancellationToken cancellationToken = default);
        Task<Shop?> CheckShopExistAsync(long id, CancellationToken cancellationToken = default);
        Task<Shop?> ShopNameExistsAsync(string shopName, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Shop>> GetAllShopsAsync(
            int status,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<Shop> AddShopAsync(Shop shop, CancellationToken cancellationToken = default);
        Task<List<Shop>> AddShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default);
        Task<Shop> UpdateShopAsync(Shop shop,CancellationToken cancellationToken = default);
        Task<List<Shop>> UpdateShopsAsync(List<Shop> shops, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteShopAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> DeleteShopAsync(long id, CancellationToken cancellationToken = default);
    }
}

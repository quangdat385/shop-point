namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;

    public interface IDiscountRepository
    {
        Task<Discount?> GetDiscountByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<Discount?> GetDiscountByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<Discount?> CheckDiscountExistAsync(long id, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Discount>> GetAllDiscountsAsync(bool isActive, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Discount>> SearchDiscountAsync(
            bool isActive,
            SearchByRequest[] searchBies, SortByRequest sortBy, int page, int limit, CancellationToken cancellationToken = default);
        Task<Discount> AddDiscountAsync(Discount discount, CancellationToken cancellationToken = default);
        Task<List<Discount>> AddRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default);
        Task<Discount> UpdateDiscountAsync(Discount discount, CancellationToken cancellationToken = default);
        Task<List<Discount>> UpdateRangeDiscountAsync(List<Discount> discounts, CancellationToken cancellationToken = default);
        Task<bool> DeleteDiscountAsync(long id, CancellationToken cancellationToken = default);
        Task<List<Discount>> GetActiveDiscountsAsync(CancellationToken cancellationToken = default);
        Task<List<Discount>> GetDiscountsByProductIdAsync(long productId, CancellationToken cancellationToken = default);
        Task<bool> UpdateUsageCountAsync(long discountId, CancellationToken cancellationToken = default);
    }
}

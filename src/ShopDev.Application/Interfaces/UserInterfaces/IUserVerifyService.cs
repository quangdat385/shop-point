using ShopDev.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ShopDev.Application.Models;

namespace ShopDev.Application.Interfaces
{
    public interface IUserVerifyService
    {
        Task<UserVerify?> GetUserVerifyByIdAsync(long id, CancellationToken ct = default);
        Task<UserVerify?> GetByVerifyKeyAsync(string verifyKey, CancellationToken ct = default);
        Task<UserVerify?> GetByVerifyKeyHashAsync(string verifyKeyHash, CancellationToken ct = default);
        Task<PaginationResponse<UserVerify>> GetUserVerifiesByTypeAsync(int verifyType ,int page, int limit,SortByRequest sortBy, CancellationToken ct = default);
        Task<PaginationResponse<UserVerify>> GetListUserVerifyAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserVerify> AddAsync(UserVerify userVerify, CancellationToken ct = default);
        Task<UserVerify> UpdateAsync(UserVerify userVerify, CancellationToken ct = default);
        Task<bool> DeleteAsync(string verifyKey, CancellationToken ct = default);
    }
}

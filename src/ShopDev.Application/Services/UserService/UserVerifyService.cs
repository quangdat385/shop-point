namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class UserVerifyService : IUserVerifyService
    {
        private readonly IUserVerifyRepository _verifyRepository;
        public UserVerifyService(IUserVerifyRepository verifyRepository)
        {
            _verifyRepository = verifyRepository;
        }
        public async Task<UserVerify?> GetUserVerifyByIdAsync(long id, CancellationToken ct = default)
        {
            var userVerify = await _verifyRepository.GetUserVerifyByIdAsync(id, ct);
            return userVerify!;
        }
        public async Task<UserVerify?> GetByVerifyKeyAsync(string verifyKey, CancellationToken ct =default)
        {
            var userVerify = await _verifyRepository.GetByVerifyKeyAsync(verifyKey, ct);
            return userVerify!;
        }
        public async Task<UserVerify?> GetByVerifyKeyHashAsync(string verifyKeyHash, CancellationToken ct =default)
        {
            var userVerify = await _verifyRepository.GetByVerifyKeyHashAsync(verifyKeyHash, ct= default);
            return userVerify!;
        }
        public async Task<PaginationResponse<UserVerify>> GetUserVerifiesByTypeAsync(int verifyType, int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var userVerifies = await _verifyRepository.GetUserVerifiesByTypeAsync(verifyType, page, limit, sortBy, ct);
            return userVerifies;
        }
        public async Task<PaginationResponse<UserVerify>> GetListUserVerifyAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var userVerifies = await _verifyRepository.GetListUserVerifyAsync(page, limit, sortBy, ct);
            return userVerifies;
        }
        public async Task<UserVerify> AddAsync(UserVerify entity, CancellationToken ct = default)
        {
            var addedEntity = await _verifyRepository.AddAsync(entity, ct);
            return addedEntity;
        }
        public async Task<UserVerify> UpdateAsync(UserVerify entity, CancellationToken ct = default)
        {
            var updatedEntity = await _verifyRepository.UpdateAsync(entity, ct);
            return updatedEntity;
        }
        public async Task<bool> DeleteAsync(string verifyKey, CancellationToken ct = default)
        {
            var result = await _verifyRepository.DeleteAsync(verifyKey, ct);
            return result;
        }

    }
}

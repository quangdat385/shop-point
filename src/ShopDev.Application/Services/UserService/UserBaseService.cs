using ShopDev.Application.Interfaces;
using ShopDev.Application.Mapper;
using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShopDev.Application.Services
{
    public class UserBaseService : IUserBaseService
    {
        private readonly IUserBaseRepository _repo;
        private readonly ICacheService _cache;

        public UserBaseService(IUserBaseRepository repo, ICacheService cache)
        {
            _repo = repo;
            _cache = cache;
        }

        // Implemented method (rename to match interface)
        public async Task<UserBase?> GetByUserAcctAsync(string userAcct, CancellationToken ct = default)
        {
            // Example logic, you can cache if needed
            var user = await _repo.GetUserByUserAccountAsync(userAcct, ct);
            return user!;
        }
        public async Task<List<UserUserRole>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default)
        {
            // Example logic
            var roles = await _repo.GetUserRolesByUserIdAsync(userId, ct);
            return roles;
        }
        public async Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> roleIds, CancellationToken ct = default)
        {
            var result = await _repo.GrantRolesAsync(userId, roleIds, ct);
            return result;
        }
        public async Task<UserBase> CreateWithRoles(UserBase entity, List<string> roleNames, CancellationToken ct = default)
        {
            return await _repo.CreateUserWithRolesAsync(entity, roleNames, ct);
        }
        public async Task<UserBase?> GetByIdAsync(long id, CancellationToken ct = default)
        {
           return await _repo.GetUserByIdAsync(id, ct);
        }

        public async Task<PaginationResponse<UserBase>> GetAllAsync(int page, int limit,SortByRequest sortBy, CancellationToken ct = default)
        {
            // Implement your logic here
            var users = await _repo.GetAllAsync(page, limit,sortBy, ct); // updated to include pagination parameters
            return users; // return the result directly as PaginationResponse<UserBase> from the repository
        }

        public async Task<UserBase> AddAsync(UserBase entity, CancellationToken ct = default)
        {
            return await _repo.CreateAsync(entity, ct); // updated to call the correct method
        }

        public async Task<UserBase> UpdateAsync(UserBase entity, CancellationToken ct = default)
        {
            return await _repo.UpdateAsync(entity, ct); // updated to call the correct method
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            return await _repo.DeleteAsync(id, ct);
        }
    }
}

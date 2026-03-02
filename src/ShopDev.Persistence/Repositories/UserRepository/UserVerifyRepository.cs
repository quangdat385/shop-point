namespace ShopDev.Persistence.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using System;
    using System.Linq;
    using System.Net.WebSockets;
    using System.Threading;
    using System.Threading.Tasks;

    public class UserVerifyRepository : IUserVerifyRepository
    {
        private readonly AppDbContext _db;

        public UserVerifyRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<UserVerify?> GetUserVerifyByIdAsync(long id, CancellationToken ct = default)
        {
            return await _db.UserVerifies.FirstOrDefaultAsync(uv => uv.Id == id, ct);
        }

        public async Task<UserVerify?> GetByVerifyKeyAsync(string verifyKey, CancellationToken ct = default)
        {
            return await _db.UserVerifies.FirstOrDefaultAsync(uv => uv.VerifyKey == verifyKey, ct);
        }

        public async Task<UserVerify?> GetByVerifyKeyHashAsync(string verifyKeyHash, CancellationToken ct = default)
        {
            return await _db.UserVerifies.FirstOrDefaultAsync(uv => uv.VerifyKeyHash == verifyKeyHash, ct);
        }

        // Fix: remove optional defaults before required parameter to satisfy CS1737 and match the interface.
        public async Task<PaginationResponse<UserVerify>> GetUserVerifiesByTypeAsync(int verifyType, int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var query = _db.UserVerifies
                .AsQueryable()
                .Where(uv => uv.VerifyType == verifyType);

            // Apply sorting based on provided SortByRequest[]
            if (sortBy != null)
            {
                IOrderedQueryable<UserVerify>? ordered = null;

                var ascending = string.Equals(sortBy.Order, "asc", StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.Id) : query.OrderByDescending(uv => uv.Id))
                            : (ascending ? ordered.ThenBy(uv => uv.Id) : ordered.ThenByDescending(uv => uv.Id));
                        break;

                    case "VerifyType":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.VerifyType) : query.OrderByDescending(uv => uv.VerifyType))
                            : (ascending ? ordered.ThenBy(uv => uv.VerifyType) : ordered.ThenByDescending(uv => uv.VerifyType));
                        break;

                    case "IsVerified":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.IsVerified) : query.OrderByDescending(uv => uv.IsVerified))
                            : (ascending ? ordered.ThenBy(uv => uv.IsVerified) : ordered.ThenByDescending(uv => uv.IsVerified));
                        break;

                    case "IsDeleted":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.IsDeleted) : query.OrderByDescending(uv => uv.IsDeleted))
                            : (ascending ? ordered.ThenBy(uv => uv.IsDeleted) : ordered.ThenByDescending(uv => uv.IsDeleted));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.CreatedAt) : query.OrderByDescending(uv => uv.CreatedAt))
                            : (ascending ? ordered.ThenBy(uv => uv.CreatedAt) : ordered.ThenByDescending(uv => uv.CreatedAt));
                        break;

                    default:
                        break;
                }

                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                // Default sort to stable ordering
                query = query.OrderBy(uv => uv.CreatedAt);
            }
            var totalItems = await query.CountAsync(ct);
            // Paging: only apply when limit > 0
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }
            var items = await query.ToListAsync(ct);
            var totalPages = limit > 0 ? (int)Math.Ceiling((double)totalItems / limit) : 1;

            return new PaginationResponse<UserVerify>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }

        public async Task<PaginationResponse<UserVerify>> GetListUserVerifyAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var query = _db.UserVerifies.AsQueryable();
            // Apply sorting based on provided SortByRequest
            if (sortBy != null)
            {
                IOrderedQueryable<UserVerify>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.Id) : query.OrderByDescending(uv => uv.Id))
                            : (ascending ? ordered.ThenBy(uv => uv.Id) : ordered.ThenByDescending(uv => uv.Id));
                        break;
                    case "VerifyType":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.VerifyType) : query.OrderByDescending(uv => uv.VerifyType))
                            : (ascending ? ordered.ThenBy(uv => uv.VerifyType) : ordered.ThenByDescending(uv => uv.VerifyType));
                        break;
                    case "IsVerified":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.IsVerified) : query.OrderByDescending(uv => uv.IsVerified))
                            : (ascending ? ordered.ThenBy(uv => uv.IsVerified) : ordered.ThenByDescending(uv => uv.IsVerified));
                        break;
                    case "IsDeleted":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.IsDeleted) : query.OrderByDescending(uv => uv.IsDeleted))
                            : (ascending ? ordered.ThenBy(uv => uv.IsDeleted) : ordered.ThenByDescending(uv => uv.IsDeleted));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(uv => uv.CreatedAt) : query.OrderByDescending(uv => uv.CreatedAt))
                            : (ascending ? ordered.ThenBy(uv => uv.CreatedAt) : ordered.ThenByDescending(uv => uv.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                // Default sort to stable ordering
                query = query.OrderBy(uv => uv.CreatedAt);
            }
            var totalItems = await query.CountAsync(ct);
            // Paging: only apply when limit
            if (limit > 0)
            {
                if (page < 1)
                    page = 1;
                query = query.Skip((page - 1) * limit).Take(limit);
            }

            var items = await query.ToListAsync(ct);
            var totalPages = limit > 0 ? (int)Math.Ceiling((double)totalItems / limit) : 1;

            return new PaginationResponse<UserVerify>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };

        }

        public async Task<UserVerify> AddAsync(UserVerify userVerify, CancellationToken ct = default)
        {
            _db.UserVerifies.Add(userVerify);
            await _db.SaveChangesAsync(ct);
            return userVerify;
        }

        public async Task<UserVerify> UpdateAsync(UserVerify userVerify, CancellationToken ct = default)
        {
            _db.UserVerifies.Update(userVerify);
            await _db.SaveChangesAsync(ct);
            return userVerify;
        }

        public async Task<bool> DeleteAsync(string verifyKey, CancellationToken ct = default)
        {
            var userVerify = await _db.UserVerifies.FirstOrDefaultAsync(uv => uv.VerifyKey == verifyKey, ct);
            if (userVerify != null)
            {
                _db.UserVerifies.Remove(userVerify);
                await _db.SaveChangesAsync(ct);
                return true;
            }
            return false;
        }
    }
}

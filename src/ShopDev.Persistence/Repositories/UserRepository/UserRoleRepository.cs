namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Persistence;
    using ShopDev.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly AppDbContext _db;
        public UserRoleRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserRole?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            return await _db.UserRoles.FindAsync(new object[] { id }, cancellationToken);
        }
        public async Task<List<UserRole>> GetAllAsync(SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var query = _db.UserRoles.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<UserRole>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ur => ur.Id) : query.OrderByDescending(ur => ur.Id))
                            : (ascending ? ordered.ThenBy(ur => ur.Id) : ordered.ThenByDescending(ur => ur.Id));
                        break;
                    case "RoleName":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ur => ur.RoleName) : query.OrderByDescending(ur => ur.RoleName))
                            : (ascending ? ordered.ThenBy(ur => ur.RoleName) : ordered.ThenByDescending(ur => ur.RoleName));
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
                query = query.OrderBy(ur => ur.CreatedAt);
            }
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<List<UserRole>> GetByIdsAsync(List<long> ids, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
           var query = _db.UserRoles.AsQueryable();
           query = query.Where(ur => ids.Contains(ur.Id));
           if (sortBy != null)
           {
               IOrderedQueryable<UserRole>? ordered = null;
               var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
               switch (sortBy.Field)
               {
                   case "Id":
                       ordered = ordered == null
                           ? (ascending ? query.OrderBy(ur => ur.Id) : query.OrderByDescending(ur => ur.Id))
                           : (ascending ? ordered.ThenBy(ur => ur.Id) : ordered.ThenByDescending(ur => ur.Id));
                       break;
                   case "RoleName":
                       ordered = ordered == null
                           ? (ascending ? query.OrderBy(ur => ur.RoleName) : query.OrderByDescending(ur => ur.RoleName))
                           : (ascending ? ordered.ThenBy(ur => ur.RoleName) : ordered.ThenByDescending(ur => ur.RoleName));
                       break;
                   default:
                       break;
               }
               if (ordered != null)
               {
                   query = ordered;
                }
            }else
            {
                query = query.OrderBy(ur => ur.CreatedAt);
            }
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<UserRole?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _db.UserRoles.FirstOrDefaultAsync(ur => ur.RoleName == roleName, cancellationToken);
        }
        public async Task<List<UserRole>> GetByUserCreated(long userCreated, SortByRequest sortBy, CancellationToken cancellationToken)
        {
            var query = _db.UserRoles.AsQueryable();
            query = query.Where(ur => ur.UserCreated == userCreated);
            if (sortBy != null)
            {
                IOrderedQueryable<UserRole>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.Id) : query.OrderByDescending(ur => ur.Id))
                                : (ascending ? ordered.ThenBy(ur => ur.Id) : ordered.ThenByDescending(ur => ur.Id));
                            break;
                        case "RoleName":
                            ordered = ordered == null
                                ? (ascending ? query.OrderBy(ur => ur.RoleName) : query.OrderByDescending(ur => ur.RoleName))
                                : (ascending ? ordered.ThenBy(ur => ur.RoleName) : ordered.ThenByDescending(ur => ur.RoleName));
                            break;
                        default:
                            break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            } else
            {
                query = query.OrderBy(ur => ur.CreatedAt);
            }
            return await query.ToListAsync(cancellationToken);
        }
        public async Task<UserRole> AddAsync(UserRole entity, CancellationToken cancellationToken = default)
        {
            _db.UserRoles.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return entity;
        }
        public async Task<UserRole> UpdateAsync(UserRole entity, CancellationToken cancellationToken = default)
        {
            _db.UserRoles.Update(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return entity;
        }
        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var entity = await _db.UserRoles.FindAsync(new object[] { id }, cancellationToken);
            if (entity == null)
            {
                return false;
            }
            _db.UserRoles.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

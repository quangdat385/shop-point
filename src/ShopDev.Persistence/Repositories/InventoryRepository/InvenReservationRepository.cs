namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;
    public class InvenReservationRepository : IInvenReservationRepository
    {
        private readonly AppDbContext _db;
        public InvenReservationRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<InvenReservation?> GetInvenReservationByIdAsync(long invenReservationId, CancellationToken cancellationToken = default)
        {
            return await _db.InvenReservations
                .Where(ir => ir.Id == invenReservationId)
                .Include(ir => ir.Inventory)
                .Include(ir => ir.Cart)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<InvenReservation?> CheckInvenReservationExist(long invenReservationId, CancellationToken cancellationToken = default)
        {
            return await _db.InvenReservations
                .Where(ir => ir.Id == invenReservationId)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<InvenReservation?> GetInvenReservationByCartIdAsync(long cartId, CancellationToken cancellationToken = default)
        {
            return await _db.InvenReservations
                .Where(ir => ir.CartId == cartId)
                .Include(ir => ir.Inventory)
                .Include(ir => ir.Cart)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<InvenReservation>> GetInvenReservationsByInventoryIdAsync(
            long inventoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.InvenReservations.AsQueryable();
            query = query.Where(ir => ir.InventoryId == inventoryId)
                .Include(ir => ir.Inventory)
                .Include(ir => ir.Cart);
            // Apply sorting
            if (sortBy != null)
            {
                IOrderedQueryable<InvenReservation>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.Id) : query.OrderByDescending(ir => ir.Id))
                            : (ascending ? ordered.ThenBy(ir => ir.Id) : ordered.ThenByDescending(ir => ir.Id));
                        break;
                        case "Quantity":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.Quantity) : query.OrderByDescending(ir => ir.Quantity))
                            : (ascending ? ordered.ThenBy(ir => ir.Quantity) : ordered.ThenByDescending(ir => ir.Quantity));
                        break;
                        case "CreateAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.CreateAt) : query.OrderByDescending(ir => ir.CreateAt))
                            : (ascending ? ordered.ThenBy(ir => ir.CreateAt) : ordered.ThenByDescending(ir => ir.CreateAt));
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
                query = query.OrderByDescending(ir => ir.CreateAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<InvenReservation>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<InvenReservation>> GetAllInvenReservationAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.InvenReservations
                .Include(ir => ir.Inventory)
                .Include(ir => ir.Cart)
                .AsQueryable();
            // Apply sorting
            if (sortBy != null)
            {
                IOrderedQueryable<InvenReservation>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.Id) : query.OrderByDescending(ir => ir.Id))
                            : (ascending ? ordered.ThenBy(ir => ir.Id) : ordered.ThenByDescending(ir => ir.Id));
                        break;
                        case "Quantity":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.Quantity) : query.OrderByDescending(ir => ir.Quantity))
                            : (ascending ? ordered.ThenBy(ir => ir.Quantity) : ordered.ThenByDescending(ir => ir.Quantity));
                        break;
                        case "CreateAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(ir => ir.CreateAt) : query.OrderByDescending(ir => ir.CreateAt))
                            : (ascending ? ordered.ThenBy(ir => ir.CreateAt) : ordered.ThenByDescending(ir => ir.CreateAt));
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
                query = query.OrderByDescending(ir => ir.CreateAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<InvenReservation>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages
            };
        }
        public async Task<InvenReservation> CreateInvenReservationAsync(InvenReservation invenReservation, CancellationToken cancellationToken = default)
        {
            _db.InvenReservations.Add(invenReservation);
            await _db.SaveChangesAsync(cancellationToken);
            return invenReservation;
        }
        public async Task<InvenReservation> UpdateInvenReservationAsync(InvenReservation invenReservation , CancellationToken cancellationToken = default)
        {
            _db.InvenReservations.Update(invenReservation);
            await _db.SaveChangesAsync(cancellationToken);
            return invenReservation;
        }
        public async Task<bool> DeleteInvenReservationAsync(long id, CancellationToken cancellationToken = default)
        {
            var invenReservation = await _db.InvenReservations.FindAsync(new object[] { id }, cancellationToken);
            if (invenReservation == null)
            {
                return false;
            }
            _db.InvenReservations.Remove(invenReservation);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}

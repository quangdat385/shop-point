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
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _db;
        public PaymentRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Payment> CreatePaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            await _db.Payments.AddAsync(payment, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return payment;
        }
        public async Task<bool> DeletePaymentAsync(long paymentId, CancellationToken cancellationToken = default)
        {
            var payment = await _db.Payments.FindAsync(new object[] { paymentId }, cancellationToken);
            if (payment == null)
            {
                return false;
            }
            _db.Payments.Remove(payment);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<Payment?> CheckPaymentExistAsync(long paymentId, CancellationToken cancellationToken = default)
        {
            return await _db.Payments
                .Where(p => p.Id == paymentId)
                .Include(p => p.Transaction)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<Payment?> GetPaymentByIdAsync(long paymentId, string status, CancellationToken cancellationToken = default)
        {
            return await _db.Payments
                .Where(p => p.Id == paymentId && p.Status == status)
                .Include(p => p.Transaction)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<PaginationResponse<Payment>> GetPaymentsByUserIdAsync(
            long userId,
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Payments.AsQueryable();
            query = query.Where(p => p.UserId == userId && p.Status == status);
            if (sortBy != null)
            {
                IOrderedQueryable<Payment>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.Id) : query.OrderByDescending(p => p.Id))
                            : (ascending ? ordered.ThenBy(p => p.Id) : ordered.ThenByDescending(p => p.Id));
                        break;
                    case "Amount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.Amount) : query.OrderByDescending(p => p.Amount))
                            : (ascending ? ordered.ThenBy(p => p.Amount) : ordered.ThenByDescending(p => p.Amount));
                        break;
                    case "TransactionId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.TransactionId) : query.OrderByDescending(p => p.TransactionId))
                            : (ascending ? ordered.ThenBy(p => p.TransactionId) : ordered.ThenByDescending(p => p.TransactionId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt))
                            : (ascending ? ordered.ThenBy(p => p.CreatedAt) : ordered.ThenByDescending(p => p.CreatedAt));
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
                query = query.OrderByDescending(p => p.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Payment>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<PaginationResponse<Payment>> GetAllPaymentAsync(
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Payments.AsQueryable();
            query = query.Where(p => p.Status == status);
            if (sortBy != null)
            {
                IOrderedQueryable<Payment>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.Id) : query.OrderByDescending(p => p.Id))
                            : (ascending ? ordered.ThenBy(p => p.Id) : ordered.ThenByDescending(p => p.Id));
                        break;
                    case "Amount":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.Amount) : query.OrderByDescending(p => p.Amount))
                            : (ascending ? ordered.ThenBy(p => p.Amount) : ordered.ThenByDescending(p => p.Amount));
                        break;
                    case "TransactionId":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.TransactionId) : query.OrderByDescending(p => p.TransactionId))
                            : (ascending ? ordered.ThenBy(p => p.TransactionId) : ordered.ThenByDescending(p => p.TransactionId));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt))
                            : (ascending ? ordered.ThenBy(p => p.CreatedAt) : ordered.ThenByDescending(p => p.CreatedAt));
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
                query = query.OrderByDescending(p => p.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Payment>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Payment> UpdatePaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            var existingPayment = await _db.Payments.FindAsync(new object[] { payment.Id }, cancellationToken);
            if (existingPayment == null)
            {
                throw new KeyNotFoundException($"Payment with ID {payment.Id} not found.");
            }
            _db.Payments.Update(payment);
            await _db.SaveChangesAsync(cancellationToken);
            return payment;
        }
    }
}

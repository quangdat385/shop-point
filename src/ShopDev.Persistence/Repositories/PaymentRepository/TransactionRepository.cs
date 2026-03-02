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
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _db;
        public TransactionRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<Transaction> CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
        {
            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync(cancellationToken);
            return transaction;
        }
        public async Task<bool> DeleteTransactionAsync(long transactionId, CancellationToken cancellationToken = default)
        {
            var transaction = await _db.Transactions.FindAsync(new object[] { transactionId }, cancellationToken);
            if (transaction == null)
            {
                return false;
            }
            _db.Transactions.Remove(transaction);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        public async Task<PaginationResponse<Transaction>> GetAllTransactionAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.Transactions.AsQueryable();
            if (sortBy != null)
            {
                IOrderedQueryable<Transaction>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(t => t.Id) : query.OrderByDescending(t => t.Id))
                            : (ascending ? ordered.ThenBy(t => t.Id) : ordered.ThenByDescending(t => t.Id));
                        break;
                    case "TransactionDate":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(t => t.TransactionDate) : query.OrderByDescending(t => t.TransactionDate))
                            : (ascending ? ordered.ThenBy(t => t.TransactionDate) : ordered.ThenByDescending(t => t.TransactionDate));
                        break;
                    case "AmountIn":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(t => t.AmountIn) : query.OrderByDescending(t => t.AmountIn))
                            : (ascending ? ordered.ThenBy(t => t.AmountIn) : ordered.ThenByDescending(t => t.AmountIn));
                        break;
                    case "AmountOut":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(t => t.AmountOut) : query.OrderByDescending(t => t.AmountOut))
                            : (ascending ? ordered.ThenBy(t => t.AmountOut) : ordered.ThenByDescending(t => t.AmountOut));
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
                query = query.OrderByDescending(t => t.CreatedAt);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<Transaction>
            {
                Items = items,
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages

            };
        }
        public async Task<Transaction?> GetTransactionByIdAsync(
            long transactionId,
            CancellationToken cancellationToken = default)
        {
            return await _db.Transactions.FindAsync(new object[] { transactionId }, cancellationToken);
        }
        public async Task<Transaction> UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
        {
            var existingTransaction = await _db.Transactions.FindAsync(new object[] { transaction.Id }, cancellationToken);
            if (existingTransaction == null)
            {
                throw new KeyNotFoundException($"Transaction with Id {transaction.Id} not found.");
            }
            _db.Entry(existingTransaction).CurrentValues.SetValues(transaction);
            await _db.SaveChangesAsync(cancellationToken);
            return existingTransaction;
        }
    }
}

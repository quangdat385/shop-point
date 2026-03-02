namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface ITransactionRepository
    {
        Task<Transaction> CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
        Task<Transaction?> GetTransactionByIdAsync(
            long transactionId,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Transaction>> GetAllTransactionAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);

        Task<Transaction> UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
        Task<bool> DeleteTransactionAsync(long transactionId, CancellationToken cancellationToken = default);
    }
}

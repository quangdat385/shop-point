namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IPaymentRepository
    {
        Task<Payment> CreatePaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<Payment?> CheckPaymentExistAsync(long paymentId, CancellationToken cancellationToken = default);
        Task<Payment?> GetPaymentByIdAsync(
            long paymentId,
            string status,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Payment>> GetPaymentsByUserIdAsync(
            long userId,
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<Payment>> GetAllPaymentAsync(
            string status,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
     
        Task<Payment> UpdatePaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<bool> DeletePaymentAsync(long paymentId, CancellationToken cancellationToken = default);
    }
}

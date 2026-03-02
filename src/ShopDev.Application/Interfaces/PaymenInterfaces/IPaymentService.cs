namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IPaymentService
    {
        // payment service methods
        //Task<PaymentResponse> CreatePaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        //Task<PaymentResponse> CheckPaymentExistAsync(long paymentId, CancellationToken cancellationToken = default);
        //Task<PaymentResponse> GetPaymentByIdAsync(
        //    long paymentId,
        //    string status,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<PaymentResponse>> GetPaymentsByUserIdAsync(
        //    long userId,
        //    string status,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<PaymentResponse>> GetAllPaymentAsync(
        //    string status,
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);

        //Task<PaymentResponse> UpdatePaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        //Task<bool> DeletePaymentAsync(long paymentId, CancellationToken cancellationToken = default);
        // transactional methods
        //Task<TransactionResponse> CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
        //Task<TransactionResponse?> GetTransactionByIdAsync(
        //    long transactionId,
        //    CancellationToken cancellationToken = default);
        //Task<PaginationResponse<TransactionResponse>> GetAllTransactionAsync(
        //    SortByRequest sortBy,
        //    int page,
        //    int limit,
        //    CancellationToken cancellationToken = default);

        //Task<TransactionResponse> UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default);
        //Task<bool> DeleteTransactionAsync(long transactionId, CancellationToken cancellationToken = default);
    }
}

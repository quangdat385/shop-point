namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    public class ToPaymentResponseMapper
    {
        public static PaymentResponse ToPaymentResponse(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                OrderNumber = payment.OrderNumber,
                Code = payment.Code,
                UserId = payment.UserId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                Transaction = payment.Transaction != null ? ToTransactionResponseMapper.ToTransactionResponse(payment.Transaction) : null
            };
        }
        public static PaymentResponse ToAdminPaymentResponse(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                OrderNumber = payment.OrderNumber,
                Code = payment.Code,
                UserId = payment.UserId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                Transaction = payment.Transaction != null ? ToTransactionResponseMapper.ToTransactionResponse(payment.Transaction) : null,
                CreatedAt = payment.CreatedAt != default ? payment.CreatedAt : null,
                UpdatedAt = payment.UpdatedAt != default ? payment.UpdatedAt : null,
            };
        }
        public static List<PaymentResponse> ToPaymentResponseList(List<Payment> payments)
        {
            List<PaymentResponse> paymentResponses = new List<PaymentResponse>();
            foreach (var payment in payments)
            {
                paymentResponses.Add(ToPaymentResponse(payment));
            }
            return paymentResponses;
        }
        public static List<PaymentResponse> ToAdminPaymentResponseList(List<Payment> payments)
        {
            List<PaymentResponse> paymentResponses = new List<PaymentResponse>();
            foreach (var payment in payments)
            {
                paymentResponses.Add(ToAdminPaymentResponse(payment));
            }
            return paymentResponses;
        }
    }
}

namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    public class ToTransactionResponseMapper
    {
        public static TransactionResponse ToTransactionResponse(Transaction transaction)
        {
            return new TransactionResponse
            {
                Id = transaction.Id,
                Gateway = transaction.Gateway,
                TransactionDate = transaction.TransactionDate,
                AccountNumber = transaction.AccountNumber,
                SubAccount = transaction.SubAccount,
                AmountIn = transaction.AmountIn,
                AmountOut = transaction.AmountOut,
                Accumulated = transaction.Accumulated,
                Code = transaction.Code,
                TransactionContent = transaction.TransactionContent,
                ReferenceNumber = transaction.ReferenceNumber,
                Body = transaction.Body
            };
        }
        public static TransactionResponse ToAdminTransactionResponse(Transaction transaction)
        {
            return new TransactionResponse
            {
                Id = transaction.Id,
                Gateway = transaction.Gateway,
                TransactionDate = transaction.TransactionDate,
                AccountNumber = transaction.AccountNumber,
                SubAccount = transaction.SubAccount,
                AmountIn = transaction.AmountIn,
                AmountOut = transaction.AmountOut,
                Accumulated = transaction.Accumulated,
                Code = transaction.Code,
                TransactionContent = transaction.TransactionContent,
                ReferenceNumber = transaction.ReferenceNumber,
                Body = transaction.Body,
                CreatedAt = transaction.CreatedAt != default ? transaction.CreatedAt : null,
                UpdatedAt = transaction.UpdatedAt != default ? transaction.UpdatedAt : null,
            };
        }
        public static List<TransactionResponse> ToTransactionResponseList(List<Transaction> transactions)
        {
            List<TransactionResponse> transactionResponses = new List<TransactionResponse>();
            foreach (var transaction in transactions)
            {
                transactionResponses.Add(ToTransactionResponse(transaction));
            }
            return transactionResponses;
        }
        public static List<TransactionResponse> ToAdminTransactionResponseList(List<Transaction> transactions)
        {
            List<TransactionResponse> transactionResponses = new List<TransactionResponse>();
            foreach (var transaction in transactions)
            {
                transactionResponses.Add(ToAdminTransactionResponse(transaction));
            }
            return transactionResponses;
        }
    }
}

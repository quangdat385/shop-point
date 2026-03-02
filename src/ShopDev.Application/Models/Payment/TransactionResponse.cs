namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class TransactionResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("gateway")]
        public string Gateway { get; set; } = string.Empty;

        [JsonPropertyName("transaction_date")]
        public DateTime TransactionDate
        {
            get; set;
        }

        [JsonPropertyName("account_number")]
        [DefaultValue(null)]
        public string? AccountNumber
        {
            get; set;
        } = null;

        [JsonPropertyName("sub_account")]
        public string? SubAccount
        {
            get; set;
        }

        [JsonPropertyName("amount_in")]
        public decimal AmountIn { get; set; }

        [JsonPropertyName("amount_out")]
        public decimal AmountOut { get; set; }

        [JsonPropertyName("accumulated")]
        public decimal Accumulated { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("transaction_content")]
        public string? TransactionContent
        {
            get; set;
        }

        [JsonPropertyName("reference_number")]
        public string? ReferenceNumber
        {
            get; set;
        }

        [JsonPropertyName("body")]
        public string? Body
        {
            get; set;
        }
        
        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;
        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;
    }
}

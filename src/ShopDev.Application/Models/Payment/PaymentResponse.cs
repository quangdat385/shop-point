namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class PaymentResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("order_number")]
        public string OrderNumber { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("amount")]
        public decimal Amount
        {
            get; set;
        }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "VND";

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("payment_method")]
        [DefaultValue(null)]
        public string? PaymentMethod
        {
            get; set;
        } = null;

        [JsonPropertyName("transaction_id")]
        [DefaultValue(null)]
        public long? TransactionId
        {
            get; set;
        } = null;

        [JsonPropertyName("transaction")]
        [DefaultValue(null)]
        public TransactionResponse? Transaction
        {
            get; set;
        } = null;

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

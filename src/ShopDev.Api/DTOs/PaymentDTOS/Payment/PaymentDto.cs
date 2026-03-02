namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class PaymentDto
    {
        [Required]
        [JsonPropertyName("order_number")]
        public string OrderNumber { get; set; } = string.Empty;

        [DefaultValue(null)]
        [JsonPropertyName("code")]
        public string? Code { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("amount")]
        public decimal Amount
        {
            get; set;
        }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "VND";


        [JsonPropertyName("status")]
        [Required]
        public string Status { get; set; } = "pending";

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
    }
}

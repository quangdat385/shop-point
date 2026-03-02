namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdatePaymentDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [DefaultValue(null)]
        [JsonPropertyName("amount")]
        public decimal? Amount
        {
            get; set;
        } = null;

        [JsonPropertyName("currency")]
        public string? Currency { get; set; } = "VND";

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

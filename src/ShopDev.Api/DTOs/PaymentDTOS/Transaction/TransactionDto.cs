namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class TransactionDto
    {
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
        [DefaultValue(null)]
        public string? SubAccount
        {
            get; set;
        }
        [JsonPropertyName("amount_in")]
        [DefaultValue(null)]
        public decimal? AmountIn
        {
            get; set;
        }
        [JsonPropertyName("amount_out")]
        [DefaultValue(null)]
        public decimal? AmountOut
        {
            get; set;
        }
        [JsonPropertyName("accumulated")]
        public decimal Accumulated
        {
            get; set;
        }
        [JsonPropertyName("code")]
        [DefaultValue(null)]
        public string? Code { get; set; } = null;

        [JsonPropertyName("transaction_content")]
        [DefaultValue(null)]
        public string? TransactionContent
        {
            get; set;
        } = null;

        [JsonPropertyName("reference_number")]
        [DefaultValue(null)]
        public string? ReferenceNumber
        {
            get; set;
        } = null;
    }
}

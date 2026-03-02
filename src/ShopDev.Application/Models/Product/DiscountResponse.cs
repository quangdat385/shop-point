namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class DiscountResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        [DefaultValue(null)]
        public string? Description
        {
            get; set;
        }

        [JsonPropertyName("percentage")]
        public decimal Percentage
        {
            get; set;
        }

        // Domain: Discount.Amount is nullable (fixed amount may not be set)
        [JsonPropertyName("amount")]
        [DefaultValue(null)]
        public decimal? Amount
        {
            get; set;
        }

        [JsonPropertyName("starts_at")]
        public DateTime StartsAt
        {
            get; set;
        }

        [JsonPropertyName("ends_at")]
        public DateTime EndsAt
        {
            get; set;
        }

        [JsonPropertyName("usage_limit")]
        public int UsageLimit
        {
            get; set;
        }

        [JsonPropertyName("used_count")]
        public int UsedCount
        {
            get; set;
        }

        [JsonPropertyName("is_active")]
        public bool IsActive
        {
            get; set;
        }

        [JsonPropertyName("is_stackable")]
        public bool IsStackable
        {
            get; set;
        }

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }
}

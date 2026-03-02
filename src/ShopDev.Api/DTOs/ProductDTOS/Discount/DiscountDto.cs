namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class DiscountDto
    {
        [Required]
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        [DefaultValue(null)]
        public string? Description
        {
            get; set;
        } = null;
        [JsonPropertyName("percentage")]
        [DefaultValue(null)]
        public decimal? Percentage
        {
            get; set;
        } = null;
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
        } = false;
        [JsonPropertyName("is_stackable")]
        public bool IsStackable
        {
            get; set;
        } = false;
    }
}

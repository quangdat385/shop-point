namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using Microsoft.EntityFrameworkCore;
    public class UpdateDiscountDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [MaxLength(100)]
        [JsonPropertyName("code")]
        [DefaultValue(null)]
        public string? Code { get; set; } = null;


        [DefaultValue(null)]
        [MaxLength(500)]
        [JsonPropertyName("description")]
        public string? Description
        {
            get; set;
        } = null;
        [Range(0, 100)]
        [DefaultValue(null)]
        [JsonPropertyName("percentage")]
        public decimal? Percentage
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [Precision(18, 2)]
        [JsonPropertyName("amount")]
        public decimal? Amount
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("starts_at")]
        public DateTime? StartsAt
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("ends_at")]
        public DateTime? EndsAt
        {
            get; set;
        } = null;

        [Range(0, int.MaxValue)]
        [DefaultValue(null)]
        [JsonPropertyName("usage_limit")]
        public int? UsageLimit { get; set; } = null; //0 means unlimited

        [DefaultValue(null)]
        [JsonPropertyName("used_count")]
        public int?UsedCount { get; set; } = null;
    }
}

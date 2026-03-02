namespace ShopDev.Application.Models
{

    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using Microsoft.EntityFrameworkCore;

    public class LocationResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("slug")]
        [DefaultValue(null)]
        public string? Slug
        {
            get; set;
        }

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("state")]
        [DefaultValue(null)]
        public string? State
        {
            get; set;
        }

        [JsonPropertyName("city")]
        [DefaultValue(null)]
        public string? City
        {
            get; set;
        }

        [JsonPropertyName("address")]
        [DefaultValue(null)]
        public string? Address
        {
            get; set;
        }

        [JsonPropertyName("lat")]
        [Precision(18,4)]
        [DefaultValue(null)]
        public decimal? Lat
        {
            get; set;
        }

        [JsonPropertyName("lng")]
        [Precision(18, 4)]
        [DefaultValue(null)]
        public decimal? Lng
        {
            get; set;
        }

        [JsonPropertyName("is_active")]
        [DefaultValue(null)]
        public bool? IsActive
        {
            get; set;
        } = null;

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

namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    public sealed class LocationDto
    {
        [JsonPropertyName("name")]
        [Required]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("slug")]
        [DefaultValue(null)]
        public string? Slug
        {
            get; set;
        } = null;
        [JsonPropertyName("country")]
        [Required]
        public string Country { get; set; } = string.Empty;
        [JsonPropertyName("state")]
        [DefaultValue(null)]
        public string? State
        {
            get; set;
        } = null;
        [JsonPropertyName("city")]
        [DefaultValue(null)]
        public string? City
        {
            get; set;
        } = null;
        [JsonPropertyName("address")]
        [DefaultValue(null)]
        public string? Address
        {
            get; set;
        } = null;
        [JsonPropertyName("lat")]
        public decimal? Lat
        {
            get; set;
        }
        [JsonPropertyName("lng")]
        public decimal? Lng
        {
            get; set;
        }
        [JsonPropertyName("is_active")]
        public bool IsActive
        {
            get; set;
        } = false;
    }
}

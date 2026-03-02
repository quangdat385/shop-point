namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateLocationDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [MaxLength(200)]
        [DefaultValue(null)]
        [JsonPropertyName("name")]
        public string? Name { get; set; } = null;

        [JsonPropertyName("slug")]
        [MaxLength(200)]
        [DefaultValue(null)]
        public string? Slug { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("country")]
        public string? Country { get; set; }
        [DefaultValue(null)]
        [JsonPropertyName("state")]
        public string? State { get; set; }
        [DefaultValue(null)]
        [JsonPropertyName("city")]
        public string? City { get; set; }
        [DefaultValue(null)]
        [JsonPropertyName("address")]
        public string? Address { get; set; }
        [JsonPropertyName("lat")]
        [DefaultValue(null)]
        public decimal? Lat { get; set; }
        [JsonPropertyName("lng")]
        [DefaultValue(null)]
        public decimal? Lng { get; set; }
    }
}

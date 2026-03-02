namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.Collections.Generic;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public class BrandResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("logoUrl")]
        public string LogoUrl
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("createdAt")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;
        [JsonPropertyName("updatedAt")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;
    }
}

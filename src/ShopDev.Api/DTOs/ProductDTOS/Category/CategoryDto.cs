namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class CategoryDto
    {
        [Required, MaxLength(150)]
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(150)]
        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;
        [MaxLength(500)]
        [JsonPropertyName("description")]
        public string? Description
        {
            get; set;
        }
        [JsonPropertyName("parent_id")]
        [DefaultValue(null)]
        public long? ParentId
        {
            get; set;
        } = null;

        [JsonPropertyName("is_active")]
        public bool IsActive
        {
            get; set;
        } = false;
        [JsonPropertyName("sort")]
        public int Sort { get; set; } = 0;
    }
}

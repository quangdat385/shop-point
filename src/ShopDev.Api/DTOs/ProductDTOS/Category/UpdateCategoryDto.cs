namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class UpdateCategoryDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [DefaultValue(null)]
        [JsonPropertyName("name")]
        public string? Name { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("slug")]
        public string? Slug { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("description")]
        public string? Description
        {
            get; set;
        } = null;
        
        [JsonPropertyName("parent_id")]
        [DefaultValue(null)]
        public long? ParentId
        {
            get; set;
        } = null;

        [DefaultValue(-1)]
        [JsonPropertyName("sort")]
        public int? Sort { get; set; } = -1;
    }
}

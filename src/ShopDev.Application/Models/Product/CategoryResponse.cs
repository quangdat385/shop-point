namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.Collections.Generic;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;

    public class CategoryResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        [DefaultValue(null)]
        public string? Description
        {
            get; set;
        }

        [JsonPropertyName("parent_id")]
        [DefaultValue(null)]
        public long? ParentId
        {
            get; set;
        }

        [JsonPropertyName("is_active")]
        public bool IsActive
        {
            get; set;
        }

        [JsonPropertyName("sort")]
        [DefaultValue(null)]
        public int? Sort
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
        [JsonPropertyName("child_categories")]
        public List<CategoryResponse> ChildCategories { get; set; } = new List<CategoryResponse>();
    }
}

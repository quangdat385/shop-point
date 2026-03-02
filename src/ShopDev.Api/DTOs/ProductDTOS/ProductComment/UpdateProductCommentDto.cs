namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateProductCommentDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("content")]
        [DefaultValue(null)]
        public string? Content
        {
            get; set;
        } = null;

        [JsonPropertyName("images")]
        public List<string> Images
        {
            get; set;
        } = new List<string>();

        [JsonPropertyName("videos")]
        public List<string> Videos
        {
            get; set;
        } = new List<string>();

        [JsonPropertyName("is_deleted")]
        public bool IsDeleted
        {
            get; set;
        } = false;
    }
}

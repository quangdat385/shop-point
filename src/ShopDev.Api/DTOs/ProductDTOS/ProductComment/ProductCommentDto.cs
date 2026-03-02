namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ProductCommentDto
    {
        [Required]
        [JsonPropertyName("user_id")]
        public long UserId { get; set; }

        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("content")]
        public string Content
        {
            get; set;
        } = string.Empty;

        [Required]
        [JsonPropertyName("left")]
        public int Left
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("right")]
        public int Right
        {
            get; set;
        }
        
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
        
        [JsonPropertyName("parent_comment_id")]
        [DefaultValue(null)]
        public long? ParentCommentId
        {
            get; set;
        } = null;

        [JsonPropertyName("is_deleted")]
        [DefaultValue(false)]
        public bool IsDeleted
        {
            get; set;
        } = false;
    }
}

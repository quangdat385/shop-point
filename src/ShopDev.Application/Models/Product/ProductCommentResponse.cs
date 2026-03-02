namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Application.Models;

    public class ProductCommentResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("content")]
        public string Content
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("left")]
        public int Left
        {
            get; set;
        }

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
        public long? ParentCommentId
        {
            get; set;
        }

        [JsonPropertyName("is_deleted")]
        [DefaultValue(null)]
        public bool? IsDeleted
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
        } = null;

        [JsonPropertyName("user")]
        public UserBaseResponse? User
        {
            get; set;
        }

        [JsonPropertyName("product")]
        public SdProductResponse? Product
        {
            get; set;
        }

        [JsonPropertyName("parent_comment")]
        [DefaultValue(null)]
        public ProductCommentResponse? ParentComment
        {
            get; set;
        }
    }
}

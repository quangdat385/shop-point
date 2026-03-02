namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class MessageResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("group_id")]
        public long GroupId
        {
            get; set;
        }

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        [DefaultValue("text")]
        public string Type { get; set; } = "text";

        [JsonPropertyName("file_name")]
        public string? FileName { get; set;
        } = null;
        [JsonPropertyName("file_content_type")]
        public string? FileContentType { get; set; } = null;
        [JsonPropertyName("file_size")]
        public long? FileSize { get; set; } = null;
        [JsonPropertyName("file_url")]
        public string? FileUrl { get; set; } = null;

        public List<MessageRead> MessageReads { get; set; } = new();

        public DateTime CreatedAt
        {
            get; set;
        }
    }
}

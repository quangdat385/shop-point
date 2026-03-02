namespace ShopDev.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class NotificationResponse
    {

        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("from")]
        public long From
        {
            get; set;
        }
        [JsonPropertyName("to")]
        public long? To
        {
            get; set;
        }
        [JsonPropertyName("content")]
        public string Content
        {
            get; set;
        } = "{}";
        [JsonPropertyName("notification_reads")]
        public List<NotificationRead> NotificationReads { get; set; } = new();
        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt
        {
            get; set;
        } = default;
        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt
        {
            get; set;
        } = default;
    }
}

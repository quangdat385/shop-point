namespace ShopDev.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class GroupActivityPayload
    {
        [Required]
        [JsonPropertyName("group_id")]
        public long GroupId
        {
            get; set;
        }
        [JsonPropertyName("activity_type")]
        public string ActivityType { get; set; } = string.Empty; // user_joined, user_left, message_sent
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp
        {
            get; set;
        } = DateTime.UtcNow;
    }
}

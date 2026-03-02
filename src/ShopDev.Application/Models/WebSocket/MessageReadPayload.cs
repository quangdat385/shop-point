namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    using System.ComponentModel;
    public class MessageReadPayload
    {
        [Required]
        [JsonPropertyName("message_id")]
        public long MessageId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("readed_at")]
        public DateTime ReadedAt
        {
            get; set;
        } = default;


    }
}

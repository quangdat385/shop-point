namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class OnlineStatusPayload
    {
        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("is_online")]
        public bool IsOnline
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("last_seen")]
        public DateTime LastSeen
        {
            get; set;
        }
        [JsonPropertyName("device_type")]
        [DefaultValue(null)]
        public string? DeviceType
        {
            get; set;
        } = null;
    }
}

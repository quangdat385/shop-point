namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class TypingPayload
    {
        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("user_name")]
        public string UserName { get; set; } = string.Empty;
        [Required]
        [JsonPropertyName("group_id")]
        public long GroupId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("is_typing")]
        public bool IsTyping
        {
            get; set;
        }
    }
}

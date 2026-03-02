namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using ShopDev.Domain.Entities;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class GroupUserResponse
    {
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
        [JsonPropertyName("nick_name")]
        public string NickName { get; set; } = string.Empty;
        [JsonPropertyName("avatar")]
        public string Avatar { get; set; } = string.Empty;
        [JsonPropertyName("is_deleted")]
        public bool IsDeleted { get; set; }
        [JsonPropertyName("last_message")]
        [DefaultValue(null)]
        public string? LastMessage
        {
            get; set;
        } = null;
        [JsonPropertyName("group")]
        public Group? Group { get; set; } = null!;
        [JsonPropertyName("user_base")]
        public UserBase? UserBase { get; set; } = null;
        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt
        {
            get; set;
        } = default;
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt
        {
            get; set;
        }=  default;
    }
}

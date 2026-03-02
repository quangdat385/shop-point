namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class GroupUserRequestDto
    {
        [Required]
        [JsonPropertyName("group_id")]
        public long GroupId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [MaxLength(255)]
        [JsonPropertyName("nick_name")]
        public string NickName { get; set; } = string.Empty;
        [JsonPropertyName("avatar")]
        public string Avatar { get; set; } = string.Empty;
        [JsonPropertyName("is_deleted")]
        [DefaultValue(null)]
        public bool? IsDeleted { get; set; } = null;
    }
}

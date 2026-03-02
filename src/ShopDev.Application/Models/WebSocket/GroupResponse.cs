namespace ShopDev.Application.Models
{
    using ShopDev.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class GroupResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("title")]
        public string Title
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("description")]
        public string Description
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("type")]
        public string Type
            {
            get; set;
        } = string.Empty;
        [JsonPropertyName("background")]
        public string Background { get; set; } = "white";
        [JsonPropertyName("emoji")]
        public string Emoji { get; set; } = "haha";
        [JsonPropertyName("is_deleted")]
        public bool IsDeleted { get; set; }
        [JsonPropertyName("group_users")]
        public List<GroupUser> GroupUsers { get; set; } = new();
        [JsonPropertyName("messages")]
        [DefaultValue(null)]
        public List<Message>? Messages { get; set; } = null;
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}

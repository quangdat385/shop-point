namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class GroupRequestDto
    {
        [JsonPropertyName("title")]
        [Required]
        public string Title { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
        [JsonPropertyName("type")]
        public string Type { get; set; } = "personal";
        [JsonPropertyName("background")]
        public string Background { get; set; } = "white";
        [JsonPropertyName("emoji")]
        public string Emoji { get; set; } = "haha";
    }
}

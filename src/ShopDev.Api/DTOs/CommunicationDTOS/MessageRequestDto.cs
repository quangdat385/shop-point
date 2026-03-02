namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class MessageRequestDto
    {
        [Required]
        public long UserId
        {
            get; set;
        }
        [Required]
        public long GroupId
        {
            get; set;
        }
        [Required]
        public string Type { get; set; } = "text";

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}

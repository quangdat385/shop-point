namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;

    public class MessageFileRequestDto
    {
        [Required]
        public long UserId { get; set; }

        [Required]
        public long GroupId { get; set; }

        [Required]
        public string Type { get; set; } = "file";

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string ContentType { get; set; } = "application/octet-stream";

        [Required]
        public long FileSize { get; set; }

        // Base64-encoded file data
        [Required]
        public string Base64Data { get; set; } = string.Empty;
    }
}

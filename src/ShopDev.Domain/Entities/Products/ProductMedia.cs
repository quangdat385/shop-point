namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class ProductMedia
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long ProductId
        {
            get; set;
        }

        // 'image' | 'video'
        public string MediaType { get; set; } = "image";

        public string Url { get; set; } = string.Empty;

        public string? ThumbnailUrl
        {
            get; set;
        }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

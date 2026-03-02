namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class SkuMedia
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public string SkuNo { get; set; } = string.Empty;

        // 'image' | 'video'
        [MaxLength(20)]
        public string MediaType { get; set; } = "image";
        [MaxLength(500)]
        public string Url { get; set; } = string.Empty;
        [MaxLength(500)]  
        public string? ThumbnailUrl
        {
            get; set;
        }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

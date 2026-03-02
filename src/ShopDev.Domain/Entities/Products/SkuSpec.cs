namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class SkuSpec
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public string SkuNo { get; set; } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string SpecName { get; set; } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string SpecValue { get; set; } = string.Empty;

        public int Sort
        {
            get; set;
        }= 0;

        public DateTime CreatedAt
        {
            get; set;
        }

        public DateTime UpdatedAt
        {
            get; set;
        }
    }
}

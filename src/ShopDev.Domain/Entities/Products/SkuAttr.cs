namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class SkuAttr
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public string SkuNo { get; set; } = string.Empty;

        // JSON column in DB
        public string SkuAttrs
        {
            get; set;
        }= "{}";

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

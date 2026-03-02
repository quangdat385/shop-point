namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class SkuInventory
    {
        public long Id { get; set; }
        [Required]
        public string SkuNo { get; set; } = string.Empty;
        [Required]
        public long LocationId
        {
            get; set;
        }

        public int Stock
        {
            get; set;
        } = 0;
        [MaxLength(20)]
        public string? Uom
        {
            get; set;
        }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

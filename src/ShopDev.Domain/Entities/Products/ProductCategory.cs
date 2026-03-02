namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    // Junction table between product and category
    public class ProductCategory
    {
        
        [Required]
        public long ProductId
        {
            get; set;
        }
        [Required]
        public long CategoryId
        {
            get; set;
        }

        public SdProduct? SdProduct { get; set; } = null;

        public Category? Category { get; set; } = null;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

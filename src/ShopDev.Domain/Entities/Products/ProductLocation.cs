namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    // Junction table between product and location
    public class ProductLocation
    {
        // Table column is productId in script
        [Required]
        public long ProductId
        {
            get; set;
        }
        [Required]
        public long LocationId
        {
            get; set;
        }
        public SdProduct? SdProduct
        {
            get; set;
        }
        public Location? Location
        {
            get; set;
        }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

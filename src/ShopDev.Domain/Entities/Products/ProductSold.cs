namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class ProductSold
    {
        public long Id { get; set; }
        [Required]
        public long ProductId { get; set; }
        public int Sold { get; set; } = 0;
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

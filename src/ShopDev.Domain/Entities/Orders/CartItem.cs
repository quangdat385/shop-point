namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class CartItem
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long CartId
        {
            get; set;
        }
        [Required]
        public long ProductId
        {
            get; set;
        }
        [Required]
        public long ShopId
        {
            get; set;
        }
        [Required]
        public long SkuId
        {
            get; set;
        }
        public long? StoreId
        {
            get; set;
        }
        [Required]
        [MaxLength(255)]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        public int Quantity
        {
            get; set;
        }
        [Precision(18, 2)]
        [Required]
        public decimal UnitPrice
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal LineTotal => Quantity * UnitPrice;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Sku Sku { get; set; } = new();
    }
}

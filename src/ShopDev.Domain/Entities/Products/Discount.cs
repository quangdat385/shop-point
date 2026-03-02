namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using Microsoft.EntityFrameworkCore;
    public class Discount
    {
        public long Id
        {
            get; set;
        }
        [Required, MaxLength(100)]
        public string Code { get; set; } = string.Empty; // e.g., coupon code
        [MaxLength(500)]
        public string? Description
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal Percentage
        {
            get; set;
        } //0-100 for percent discounts
        [Precision(18, 2)]
        public decimal? Amount
        {
            get; set;
        } // fixed amount discount
        public DateTime StartsAt { get; set; }
        public DateTime EndsAt { get; set; }
        public int UsageLimit { get; set; } = 0; //0 means unlimited
        public int UsedCount { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public bool IsStackable { get; set; } = false; // can be combined with other discounts
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Join with products
        public List<ProductDiscount> ProductDiscounts { get; set; } = new();
    }
}

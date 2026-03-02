namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class ProductDiscount
    {
        [Required]
        public long ProductId
        {
            get; set;
        }
        [Required]
        public long DiscountId
        {
            get; set;
        }
        public SdProduct? SdProduct { get; set; } = null;
        public Discount? Discount { get; set; } = null;
    }
}

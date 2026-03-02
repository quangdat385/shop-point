namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    public class ProductSku
    {
        // Intended column in script usage is productId (BIGINT). Use long here.
        [Required]
        public long ProductId
        {
            get; set;
        }
        [Required]
        public long SkuId
        {
            get; set;
        }

        public SdProduct? SdProduct
        {
            get; set;
        }
        public Sku? Sku
        {
            get; set;
        }
    }
}

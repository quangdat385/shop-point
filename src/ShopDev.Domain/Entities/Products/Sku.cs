namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using Microsoft.EntityFrameworkCore;
    public class Sku
    {
        public long Id { get; set; }
        [Required]
        public string SkuNo { get; set; } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string SkuName { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? SkuDescription { get; set; }

        public byte? SkuType { get; set; }

        public byte Status { get; set; } = 0;
        [MaxLength(20)]
        public string? Uom
        {
            get; set;
        }

        public int Sort { get; set; } = 0;
        [Precision(18, 2)]
        public decimal SkuPrice { get; set; } = 0;

        public List<SkuSpec> SkuSpecs { get; set; } = new();
        public SkuAttr SkuAttr { get; set; } = new();
        public List<SkuMedia> SkuMedias { get; set; } = new();
        public List<SkuInventory> SkuInventories { get; set; } = new();
        public List<ProductSku> ProductSkus { get; set; } = new();
        public Inventory Inventory { get; set; } = new();
        public List<CartItem> CartItems { get; set; } = new();

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

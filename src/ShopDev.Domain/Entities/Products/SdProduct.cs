using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;
using System.ComponentModel;
namespace ShopDev.Domain.Entities
{
    public class SdProduct
    {
        public long Id { get; set; }
        [MaxLength(100)]
        public string? SpuNo { get; set; }
        [Required, MaxLength(255)]
        public string ProductName { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? ProductDesc { get; set; }

        public byte? ProductStatus { get; set; }
        [MaxLength(50)]
        public string ProductType { get; set; } = string.Empty;

        // JSON column in DB
        public string? ProductAttrs { get; set; }
        [MaxLength(50)]
        public string? Uom { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Required]
        public long ShopId
        {
            get; set;
        }
       

        public int Sort { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public long? BrandId { get; set;
        }
        public Brand? Brand { get; set;
        } = null;
        public List<ProductSku> ProductSkus { get; set; } = new();
        public List<ProductMedia> ProductMedias { get; set; } = new();
        public ProductSold ProductSold { get; set; } = new();
        public List<ProductRate> ProductRates { get; set; } = new();
        public List<ProductComment> ProductComments { get; set; } = new();
        public List<ProductLike> ProductLikes { get; set; } = new();
        public List<ProductCategory> ProductCategories { get; set; } = new();
        public List<ProductLocation> ProductLocations { get; set; } = new();
        public List<ProductDiscount> ProductDiscounts { get; set; } = new();
        public Shop? Shop { get; set; }
        public List<Inventory>? Inventories { get; set; } = null;
    }
}

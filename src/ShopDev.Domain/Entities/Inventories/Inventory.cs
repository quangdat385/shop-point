using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ShopDev.Domain.Entities
{
    public class Inventory
    {
        [Key]
        public long Id
        {
            get; set;
        }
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


        [Required]
        public long ShopId
        {
            get; set;
        }


        public long? StoreId
        {
            get; set;
        }

        [Required]
        public long UserCreated
        {
            get; set;
        }

        [Required]
        public int InvenStock
        {
            get; set;
        }
        public List<InvenReservation> InventoryReservations { get; set; } = new();

        public DateTime CreatedAt
        {
            get; set;
        }

        public DateTime UpdatedAt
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

        public Shop? Shop
        {
            get; set;
        }

        public Store? Store
        {
            get; set;
        }

        public UserBase? UserBase
        {
            get; set;
        }
    }
}

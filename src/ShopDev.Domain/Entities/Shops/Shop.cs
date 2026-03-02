
namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;

    public class Shop
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public string ShopName
        {
            get; set;
        } = string.Empty;
        [Required]
        public long OwnerId
        {
            get; set;
        }

        public long? InventoryId
        {
            get; set;
        }

        public int Status
        {
            get; set;
        } = 0;

        public bool IsDeleted { get; set; } = false;

        public List<Store> Stores
        {
            get; set;
        }= new();
        public DateTime CreatedAt
        {
            get; set;
        }

        public DateTime UpdatedAt
        {
            get; set;
        }
        public List<SdProduct> Products
        {
            get; set;
        } = new();
        public List<ShopManager> ShopManagers
        {
            get; set;
        } = new();
        public UserBase Owner
        {
            get; set;
        } = new();
        public List<Inventory>? Inventories
        {
            get; set;
        } = null;
    }
}

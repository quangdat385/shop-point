namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class Store
    {
        public long Id
        {
            get; set;
        }
        [MaxLength(100)]
        [Required]
        public string StoreName
        {
            get; set;
        }= string.Empty;
        [Required]
        public long ShopId
        {
            get; set;
        }
        public int Status
        {
            get; set;
        } = 0;

        public bool IsDeleted
        {
            get; set;
        } = false;

        public Shop Shop
        {
            get; set;
        } = null!;
        public List<ShopManager> StoreManagers
        {
            get; set;
        } = new List<ShopManager>();

        public List<Inventory>? Inventories
        {
            get; set;
        } = null;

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


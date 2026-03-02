namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ShopManager
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long UserId
        {
            get; set;
        }
        public long ShopId
        {
            get; set;
        }
        public long? StoreId
        {
            get; set;
        }
        public UserBase UserBase
        {
            get; set;
        } = new();
        public Shop? Shop
        {
            get; set;
        } = new();
        public Store? Store
        {
            get; set;
        } = new();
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

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ShopDev.Domain.Entities
{
    public class InvenReservation
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long InventoryId
        {
            get; set;
        }
        public Inventory Inventory { get; set; } = new();
        [Required]
        public int Quantity
        {
            get; set;
        }
        [Required]
        public long CartId
        {
            get; set;
        }
        [Required]
        public long CartItemId
        {
            get; set;
        }
        public DateTime CreateAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }
        public DateTime ExpiredAt
        {
            get; set;
        }
        public bool IsActive
        {
            get; set;
        } = false;
        public Cart Cart { get; set; } = new();
        public CartItem CartItem { get; set; } = new();
    }
}

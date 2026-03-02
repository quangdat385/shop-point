using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ShopDev.Domain.Entities
{
    public class Order
    {
        [Key]
        public long Id
        {
            get; set;
        }

        [MaxLength(50)]
        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public long UserId
        {
            get; set;
        }
        [Required]
        public long CartId
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal SubTotal
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal TaxAmount
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal DiscountAmount
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal TotalAmount
        {
            get; set;
        }
        public string Status { get; set; } = "Pending";
        public string? Notes
        {
            get; set;
        }
        public DateTime PlacedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<OrderItem> Items { get; set; } = new();
        public UserBase UserBase { get; set; } = new();
        public Cart Cart { get; set; } = new();
    }
}

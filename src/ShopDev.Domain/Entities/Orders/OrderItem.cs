using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;


namespace ShopDev.Domain.Entities
{
    public class OrderItem
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long OrderId
        {
            get; set;
        }
        [Required]
        public long ProductId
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

        [MaxLength(255)]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        public int Quantity
        {
            get; set;
        }
        [Precision(18, 2)]
        [Required]
        public decimal UnitPrice
        {
            get; set;
        }
        [Precision(18, 2)]
        public decimal LineTotal => Quantity * UnitPrice;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

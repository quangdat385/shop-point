using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class Cart
    {
        public long Id { get; set; }
        [Required]
        public long UserId
        {
            get; set;
        }
        [Required]
        public List<CartItem> Items { get; set; } = new();
        [Required]
        public int TotalQuantity { get; set; }
        [Precision(18, 2)]
        public decimal TotalAmount { get; set; }
        public bool IsCheckedOut { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserBase UserBase { get; set; } = new();
    }   
}

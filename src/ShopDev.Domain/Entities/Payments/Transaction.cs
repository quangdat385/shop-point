using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDev.Domain.Entities
{
    public class Transaction
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string Gateway { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }

        [MaxLength(100)]
        public string? AccountNumber { get; set; }

        [MaxLength(250)]
        public string? SubAccount { get; set; }

        [Column(TypeName = "decimal(20,2)")]
        public decimal AmountIn { get; set; } = 0.00m;

        [Column(TypeName = "decimal(20,2)")]
        public decimal AmountOut { get; set; } = 0.00m;

        [Column(TypeName = "decimal(20,2)")]
        public decimal Accumulated { get; set; } = 0.00m;

        [Required, MaxLength(250)]
        public string Code { get; set; } = string.Empty;

        public string? TransactionContent { get; set; }

        [MaxLength(255)]
        public string? ReferenceNumber { get; set; }

        public string? Body { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

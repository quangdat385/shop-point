using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDev.Domain.Entities
{
    public class Payment
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(64)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required, MaxLength(64)]
        public string Code { get; set; } = string.Empty;

        [Required]
        public long UserId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required, MaxLength(8)]
        public string Currency { get; set; } = "VND";

        [Required, MaxLength(32)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(32)]
        public string? PaymentMethod { get; set; }

        public long? TransactionId { get; set;
        }

        public Transaction? Transaction { get; set;
        }= null;


        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}

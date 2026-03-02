using System.ComponentModel.DataAnnotations;

namespace ShopDev.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Collections;
    public class Address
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
        [MaxLength(200)]
        public string Street
        {
            get; set;
        } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string Ward
        {
            get; set;
        } = string.Empty;
        [MaxLength(100)]
        public string? District
        {
            get; set;
        } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string City
        {
            get; set;
        } = string.Empty;
        [MaxLength(100)]
        [Required]
        public string Country
        {
            get; set;
        } = "Việt Nam";

        [MaxLength(20)]
        [Required]
        public string PostalCode
        {
            get; set;
        } = string.Empty;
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

namespace ShopDev.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using ShopDev.Domain.Entities;
    public class Customer
    {
        public long Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string FirstName
        {
          get; set;
        } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string LastName
        {
            get; set;
        } = string.Empty;

        public string? Email
        {
         get; set;
        }
        [Required]
        public string PhoneNumber
        {
            get; set;
        } = string.Empty;
        [Required]
        public string Address
        {
            get; set;
        } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";

        public long? UserId
        {
            get; set;
        }
        public UserBase? UserBase
        {
          get; set;
        } = null;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

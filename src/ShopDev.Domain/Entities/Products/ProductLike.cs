namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;

    public class ProductLike
    {
        [Required]
        public long ProductId
        {
            get; set;
        }

        [Required]
        public long UserId
        {
            get; set;
        }

        [Required]
        public int Status
        {
            get; set;
        }

        public DateTime CreatedAt
        {
            get; set;
        }

        public DateTime UpdatedAt
        {
            get; set;
        }

        public SdProduct? SdProduct
        {
            get; set;
        }

        public UserBase? UserBase
        {
            get; set;
        }
    }
}

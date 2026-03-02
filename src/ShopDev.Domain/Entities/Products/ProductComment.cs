namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;

    public class ProductComment
    {
        public int Id { get; set; }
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
        public string Content
        {
            get; set;
        } = string.Empty;

        public int Left
        {
            get; set;
        }

        public int Right
        {
            get; set;
        }

        public List<string> Images
        {
            get; set;
        } = new List<string>();

        public List<string> Videos
        {
            get; set;
        } = new List<string>();

        public long? ParentCommentId
        {
            get; set;
        }

        public bool IsDeleted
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

        public ProductComment? ParentComment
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

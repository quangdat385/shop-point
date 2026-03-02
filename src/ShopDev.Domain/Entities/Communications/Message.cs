using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
namespace ShopDev.Domain.Entities
{
    public class Message
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long GroupId { get; set; }

        [Required]
        public long UserId
        {
            get; set;
        }
        [Required]
        public string Content { get; set; } = string.Empty;
        [MaxLength(255)]
        public string Type { get; set; } = "text";
        public string? FileName
        {
            get; set;
        }= null;
        public string? FileContentType
        {
            get; set;
        }= null;
        public long? FileSize
        {
            get; set;
        }= null;
        public string? FileUrl
        {
            get; set;
        } = null;

        public List<MessageRead> MessageReads { get; set; } = new();
        public Group Group { get; set; } = null!;
        public UserBase UserBase { get; set; } = null!;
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

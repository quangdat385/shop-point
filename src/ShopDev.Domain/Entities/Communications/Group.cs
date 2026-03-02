using System.ComponentModel.DataAnnotations;

namespace ShopDev.Domain.Entities
{
    public class Group
    {
        public long Id
        {
            get; set;
        }
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(255)]
        public string Description { get; set; } = string.Empty;
        [MaxLength(50)]
        public string Type { get; set; } = "personal";
        [MaxLength(50)]
        public string Background { get; set; } = "white";
        [MaxLength(50)]
        public string Emoji { get; set; } = "haha";
        public bool IsDeleted { get; set; } = false;
        public List<GroupUser> GroupUsers { get; set; } = new();
        public List<Message> Messages { get; set; } = new();
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }= DateTime.UtcNow;
    }
}

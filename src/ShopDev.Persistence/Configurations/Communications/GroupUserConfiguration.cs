using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class GroupUserConfiguration : IEntityTypeConfiguration<GroupUser>
    {
        public void Configure(EntityTypeBuilder<GroupUser> builder)
        {
            builder.ToTable("group_users");
            builder.HasKey(gu => new { gu.GroupId, gu.UserId });

            builder.HasOne(gu => gu.Group)
                   .WithMany(g => g.GroupUsers)
                   .HasForeignKey(gu => gu.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(gu => gu.UserBase)
                   .WithMany(u =>u.GroupUsers)
                   .HasForeignKey(gu => gu.UserId);

            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserMenuConfiguration : IEntityTypeConfiguration<UserMenu>
    {
        public void Configure(EntityTypeBuilder<UserMenu> builder)
        {
            builder.ToTable("user_menus");
            builder.HasKey(e => e.Id);


            builder.HasIndex(e => e.MenuName).IsUnique();
            builder.HasIndex(e => e.MenuPid).IsUnique();
            builder.HasIndex(e => e.MenuPrefix).IsUnique();
            builder.HasIndex(e => e.UserCreated);

            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();

            builder.HasOne(e => e.UserBase)
              .WithMany(ub => ub.UserMenus)
              .HasForeignKey(e => e.UserCreated)
              .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

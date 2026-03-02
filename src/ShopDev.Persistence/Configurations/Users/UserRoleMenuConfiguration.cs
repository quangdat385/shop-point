using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserRoleMenuConfiguration : IEntityTypeConfiguration<UserRoleMenu>
    {
        public void Configure(EntityTypeBuilder<UserRoleMenu> builder)
        {
            builder.ToTable("user_role_menus");
            builder.HasKey(e => new { e.RoleId, e.MenuId });


            builder.HasOne(e => e.UserRole)
                .WithMany(r => r.RoleMenus)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.UserMenu)
                .WithMany(m => m.UserRoleMenus)
                .HasForeignKey(e => e.MenuId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

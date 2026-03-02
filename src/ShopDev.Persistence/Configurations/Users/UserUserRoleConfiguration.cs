using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserUserRoleConfiguration : IEntityTypeConfiguration<UserUserRole>
    {
        public void Configure(EntityTypeBuilder<UserUserRole> builder)
        {
            builder.ToTable("user_user_roles");
            builder.HasKey(e => new { e.UserId, e.RoleId });

            builder.Property(e => e.UserId).HasColumnName("user_id");
            builder.Property(e => e.RoleId).HasColumnName("role_id");

            builder.HasOne(e => e.UserBase)
               .WithMany(ub => ub.UserRoles)
               .HasForeignKey(e => e.UserId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.UserRole)
              .WithMany(r => r.UserRoles)
              .HasForeignKey(e => e.RoleId)
              .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

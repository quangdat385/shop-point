using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserInfoConfiguration : IEntityTypeConfiguration<UserInfo>
    {
        public void Configure(EntityTypeBuilder<UserInfo> builder)
        {
            builder.ToTable("user_infos");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.UserEmail)
                .IsRequired()
                .HasMaxLength(256)
                .HasDefaultValue(string.Empty)
                .HasComment("User email address")
                .HasColumnType("varchar(256)");
            // Cấu hình CreatedAt tự sinh bởi database
            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();

            builder.HasIndex(e => e.UserAccount).IsUnique();
            builder.HasIndex(e => e.UserMobile);
            builder.HasIndex(e => e.UserEmail);
            builder.HasIndex(e => e.UserState);
            builder.HasIndex(e => e.UserIsAuthentication);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserTwoFactorConfiguration : IEntityTypeConfiguration<UserTwoFactor>
    {
        public void Configure(EntityTypeBuilder<UserTwoFactor> builder)
        {
            builder.ToTable("user_two_factors");
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.TwoFactorAuthType);

            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();

            builder.HasOne<UserBase>()
                   .WithOne(u => u.UserTwoFactor)
                   .HasForeignKey<UserTwoFactor>("UserId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

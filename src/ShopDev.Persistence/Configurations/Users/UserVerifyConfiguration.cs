using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class UserVerifyConfiguration : IEntityTypeConfiguration<UserVerify>
    {
        public void Configure(EntityTypeBuilder<UserVerify> builder)
        {
            builder.ToTable("user_verifies");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.VerifyOtp).HasMaxLength(6);
            builder.Property(e => e.VerifyKey).HasMaxLength(255);
            builder.Property(e => e.VerifyKeyHash).HasMaxLength(255);

            builder.Property(e => e.CreatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime(6)")
                .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                .ValueGeneratedOnAddOrUpdate();

            builder.HasIndex(e => e.VerifyOtp).HasDatabaseName("idx_verify_otp");
            builder.HasIndex(e => e.VerifyKey).IsUnique();
            builder.HasIndex(e => e.VerifyKeyHash).IsUnique();
        }
    }
}

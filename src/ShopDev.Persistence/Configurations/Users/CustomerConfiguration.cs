using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customers");
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.UserId).IsUnique();

            // ✅ Timestamps với column type DATETIME(6)
            builder.Property(e => e.CreatedAt)
                   .HasColumnType("datetime(6)")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP(6)")
                   .ValueGeneratedOnAdd();

            builder.Property(e => e.UpdatedAt)
                   .HasColumnType("datetime(6)")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)")
                   .ValueGeneratedOnAddOrUpdate();

            builder.HasOne<UserBase>()
                   .WithOne()
                   .HasForeignKey<Customer>(e => e.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

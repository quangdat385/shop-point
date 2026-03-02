using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;
namespace ShopDev.Persistence.Configurations
{
    public class StoreConfiguration : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.ToTable("stores");
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => new { e.StoreName, e.ShopId }).IsUnique();
            builder.HasOne(e => e.Shop)
                   .WithMany(s => s.Stores)
                   .HasForeignKey(e => e.ShopId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Timestamps với column type DATETIME(6)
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

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configuration
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.ToTable("inventories");
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.ProductId);
            builder.HasIndex(e => e.SkuId);
            builder.HasIndex(e => e.ShopId);

            builder.HasOne(e => e.SdProduct)
                .WithMany(p => p.Inventories)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Shop)
                .WithMany(s => s.Inventories)
                .HasForeignKey(e => e.ShopId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.Store)
                .WithMany(s => s.Inventories)
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(e => e.UserBase)
                .WithMany(u => u.Inventories)
                .HasForeignKey(e => e.UserCreated)
                .OnDelete(DeleteBehavior.Restrict);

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

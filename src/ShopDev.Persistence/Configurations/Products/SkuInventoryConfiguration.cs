using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class SkuInventoryCofiguration : IEntityTypeConfiguration<SkuInventory>
    {
        public void Configure(EntityTypeBuilder<SkuInventory> builder)
        {
            builder.ToTable("sku_inventories");
            builder.HasKey(si => si.Id);
            builder.HasIndex(si => si.LocationId);
            builder.HasIndex(si => si.SkuNo);
            builder.HasIndex(si => new { si.SkuNo, si.LocationId }).IsUnique();
            builder.HasOne<Sku>()
                   .WithMany(s => s.SkuInventories)
                   .HasForeignKey(si => si.SkuNo)
                   .HasPrincipalKey(s => s.SkuNo)
                   .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình CreatedAt tự sinh bởi database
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


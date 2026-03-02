using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class SdProductConfiguration : IEntityTypeConfiguration<SdProduct>
    {
        public void Configure(EntityTypeBuilder<SdProduct> builder)
        {
            builder.ToTable("sd_products");
            builder.HasKey(e => e.Id);

            builder.HasIndex(e => e.ProductName).IsUnique();
            builder.HasIndex(e => e.SpuNo).IsUnique();

            builder.Property(e => e.ProductName)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.HasOne(e => e.Shop)
                   .WithMany(s => s.Products)
                   .HasForeignKey(e => e.ShopId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Brand)
                   .WithMany(b => b.Products)
                   .HasForeignKey(e => e.BrandId)
                   .OnDelete(DeleteBehavior.SetNull);
            // JSON column (MySQL5.7+/8.0)
            builder.Property(e => e.ProductAttrs)
                   .HasColumnType("json");

            // Optional: FULLTEXT index for text search (requires InnoDB + MySQL5.6+/8.0)
            // Note: EF migrations will emit this SQL for MySQL provider that supports it.
            builder.HasAnnotation("MySql:FullTextIndex", new[] { nameof(SdProduct.ProductName)});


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

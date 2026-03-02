using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class ProductSkuConfiguration : IEntityTypeConfiguration<ProductSku>
    {
        public void Configure(EntityTypeBuilder<ProductSku> builder)
        {
            builder.ToTable("product_skus");
            builder.HasKey(ps => new { ps.SkuId, ps.ProductId });

            builder.Property(ps => ps.SkuId)
                   .IsRequired();

            builder.Property(ps => ps.ProductId)
                   .IsRequired();

            builder.HasOne(ps => ps.SdProduct)
                   .WithMany(p => p.ProductSkus)
                   .HasForeignKey(ps => ps.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(ps => ps.Sku)
                    .WithMany(s => s.ProductSkus)
                    .HasForeignKey(ps => ps.SkuId)
                    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

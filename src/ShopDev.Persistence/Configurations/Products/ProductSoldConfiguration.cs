using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;


namespace ShopDev.Persistence.Configurations
{
    public class ProductSoldConfiguration : IEntityTypeConfiguration<ProductSold>
    {
        public void Configure(EntityTypeBuilder<ProductSold> builder)
        {
            builder.ToTable("product_solds");
            builder.HasKey(ps => ps.Id);
            builder.HasIndex(ps => ps.ProductId);
            builder.HasOne<SdProduct>()
                   .WithOne(p => p.ProductSold)
                   .HasForeignKey<ProductSold>(ps => ps.ProductId)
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

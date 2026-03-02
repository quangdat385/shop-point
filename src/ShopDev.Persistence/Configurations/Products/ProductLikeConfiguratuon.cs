namespace ShopDev.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using ShopDev.Domain.Entities;
    public class ProductLikeConfiguratuon : IEntityTypeConfiguration<ProductLike>
    {
        public void Configure(EntityTypeBuilder<ProductLike> builder)
        {
            builder.ToTable("product_likes");
            builder.HasKey(pl => new { pl.ProductId, pl.UserId });
            builder.HasIndex(pl => pl.ProductId);
            builder.HasIndex(pl => pl.UserId);

            builder.HasOne(pl => pl.SdProduct)
                   .WithMany(p => p.ProductLikes)
                   .HasForeignKey(pl => pl.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(pl => pl.UserBase)
                   .WithMany(u => u.ProductLikes)
                   .HasForeignKey(pl => pl.UserId)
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

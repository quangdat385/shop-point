namespace ShopDev.Persistence.Configurations
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using ShopDev.Domain.Entities;
    public class ProductCommentConfiguration : IEntityTypeConfiguration<ProductComment>
    {
        public void Configure(EntityTypeBuilder<ProductComment> builder)
        {
            builder.ToTable("product_comments");
            builder.HasKey(pc => pc.Id);
            builder.HasIndex(pc => pc.ProductId);
            builder.HasIndex(pc => pc.UserId);
            builder.HasIndex(pc => pc.ParentCommentId);
            builder.HasIndex(pc => new { pc.Left, pc.Right });

            builder.HasOne(pc => pc.SdProduct)
                .WithMany(p => p.ProductComments)
                .HasForeignKey(pc => pc.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(pc => pc.UserBase)
                .WithMany(u => u.ProductComments)
                .HasForeignKey(pc => pc.UserId)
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

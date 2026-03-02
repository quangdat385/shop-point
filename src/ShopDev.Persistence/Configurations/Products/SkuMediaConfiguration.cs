using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class SkuMediaConfiguration : IEntityTypeConfiguration<SkuMedia>
    {
        public void Configure(EntityTypeBuilder<SkuMedia> builder)
        {
            builder.ToTable("sku_medias");
            builder.HasKey(e => e.Id);
            builder.HasIndex(e => e.SkuNo);
            builder.HasOne<Sku>()
                   .WithMany(s => s.SkuMedias)
                   .HasForeignKey(e => e.SkuNo)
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

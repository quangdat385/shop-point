using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class ShopManagerConfiguration : IEntityTypeConfiguration<ShopManager>
    {
        public void Configure(EntityTypeBuilder<ShopManager> builder)
        {
            builder.ToTable("shop_manager");
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.UserBase)
            .WithMany(e => e.ShopManagers)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Shop)
            .WithMany(e => e.ShopManagers)
            .HasForeignKey(e => e.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Store)
            .WithMany(e => e.StoreManagers)
            .HasForeignKey(e => e.StoreId)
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

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopDev.Domain.Entities;

namespace ShopDev.Persistence.Configurations
{
    public class ProductLocationConfiguration : IEntityTypeConfiguration<ProductLocation>
    {
        public void Configure(EntityTypeBuilder<ProductLocation> builder)
        {
            builder.ToTable("product_locations");
            builder.HasKey(pl => new { pl.ProductId, pl.LocationId });
            builder.HasOne(pl => pl.SdProduct)
                .WithMany(p => p.ProductLocations)
                .HasForeignKey(pl => pl.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(pl => pl.Location)
                .WithMany(l => l.ProductLocations)
                .HasForeignKey(pl => pl.LocationId);
        }
    }
}
